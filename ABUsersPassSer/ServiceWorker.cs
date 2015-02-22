#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Mail;
using System.Text;
using AB.UsersPass.Model;
using AB.UsersPass.Model.Entity;
using AB.UsersPass.Model.Helpers;
using NCrontab;

namespace AB.UsersPass.Service
{
    public class ServiceWorker
    {
        private readonly log4net.ILog log = null;
        
        private DateTime purgeNextOccurrence = DateTime.Now;

        private readonly string purgeExtraCronTab = "";

        private ABUsersPassModel userspasspmodel = new ABUsersPassModel(true);

        private readonly string SMTP_host = "";
        private readonly int SMTP_port = 0;
        private readonly string SMTP_from = "";
        private readonly string SMTP_username = "";
        private readonly string SMTP_password = "";
        private readonly bool SMTP_enablessl = false;

        private readonly string Mail_RequestNewPassword_Subject = "";
		private readonly string Mail_RequestNewPassword_Text = "";

        public ServiceWorker()
        {
            //set current working directory and load logger files
            Directory.SetCurrentDirectory(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location));
            log4net.Config.XmlConfigurator.Configure(new FileInfo("Config.log4net"));
            log = log4net.LogManager.GetLogger("MainLogger");

            purgeExtraCronTab = ConfigurationManager.AppSettings["purgeExtraCronTab"];

            SMTP_host = ConfigurationManager.AppSettings["SMTP_host"];
            SMTP_port = Convert.ToInt16(ConfigurationManager.AppSettings["SMTP_port"]);
            SMTP_from = ConfigurationManager.AppSettings["SMTP_from"];
            SMTP_username = ConfigurationManager.AppSettings["SMTP_username"];
            SMTP_password = ConfigurationManager.AppSettings["SMTP_password"];
            SMTP_enablessl = Convert.ToBoolean(ConfigurationManager.AppSettings["SMTP_enablessl"]);

            Mail_RequestNewPassword_Subject = ConfigurationManager.AppSettings["Mail_RequestNewPassword_Subject"];
		    Mail_RequestNewPassword_Text = ConfigurationManager.AppSettings["Mail_RequestNewPassword_Text"];
        }

        public void Do()
        {
            log.Info("starting");

            try
            {
                DoSendPasswordRequestMail();
            }
            catch
            {
                log.Error("Error: exception happens computing new password requests.");
            }

            if (purgeNextOccurrence < DateTime.Now || purgeNextOccurrence == null)
            {
                CrontabSchedule c = CrontabSchedule.Parse(purgeExtraCronTab);
                purgeNextOccurrence = c.GetNextOccurrence(DateTime.Now, DateTime.Now.AddYears(1));

                try
                {
                    DoPurgePassUsersExtra();
                }
                catch
                {
                    log.Error("Error: exception happens computing purge.");
                }
            }
        }

        /// <summary>
        /// Purge old extras
        /// </summary>
        public void DoPurgePassUsersExtra()
        {
            log.Info("Purge old logs");

            userspasspmodel.PassUsersExtra.Purge();

        }

        /// <summary>
        /// Send password request mail
        /// </summary>
        public void DoSendPasswordRequestMail()
        {
            log.Info("Send password request mail");

            foreach (ugp_passusersextra passusersextra in userspasspmodel.PassUsersExtra.List(r => r.passusersextra_key == ABUserPassExtraKeys.RequestNewPasswordKey))
            {
                try
                {
                    ugp_passusers passusers = userspasspmodel.PassUsers.Find(passusersextra.passusers_id);
                    if (passusers != null)
                    {
                        userspasspmodel.PassUsersExtra.UpdateRequestNewPasswordToken(passusers.passusers_id);
                        ugp_passusersextra passusersextrat = userspasspmodel.PassUsersExtra.List(r => r.passusers_id == passusers.passusers_id && r.passusersextra_key == ABUserPassExtraKeys.RequestNewPasswordTokenKey).FirstOrDefault();
                        if (passusersextrat != null)
                        {
                            string token = passusersextrat.passusersextra_value;
                            if (!String.IsNullOrEmpty(token))
                            {
                                if (SendPasswordRequestMail(new string[] { passusers.passusers_email }, token))
                                {
                                    log.Info("Request new password mail sent for user \"" + passusers.users_id + "\"");
                                }
                                else
                                {
                                    log.Error("Error: sending request new password mail for user \"" + passusers.users_id + "\"");
                                }
                            }
                            else
                            {
                                log.Error("Error: creating request new password token for user \"" + passusers.users_id + "\"");
                            }
                        }
                        else
                        {
                            log.Error("Error: finding request new password token for user \"" + passusers.users_id + "\"");
                        }
                    }
                    else
                    {
                        log.Error("Error: finding request new password token for user \"" + passusers.users_id + "\"");
                    }
                }
                catch (Exception ex)
                {
                    log.Error("Error: sending request new password mail. " + ex.Message);
                }
            }
        }

        /// <summary>
        /// Send a password request email
        /// </summary>
        /// <param name="destmailList"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        private bool SendPasswordRequestMail(string[] destmailList, string token)
        {
            bool ret = false;

            if (destmailList.Count() > 0)
            {
                //try to send mail
                MailMessage mail = new MailMessage();

                SmtpClient SmtpServer = new SmtpClient(SMTP_host);
                SmtpServer.Port = SMTP_port;

                mail.From = new MailAddress(SMTP_from);
                SmtpServer.Credentials = new System.Net.NetworkCredential(SMTP_username, SMTP_password);
                if (SMTP_enablessl)
                    SmtpServer.EnableSsl = true;

                mail.Body = "";
                foreach (string s in destmailList)
                    mail.To.Add(s);
                mail.Subject = Mail_RequestNewPassword_Subject;
                mail.Body += Environment.NewLine;
                mail.Body += String.Format(Mail_RequestNewPassword_Text, token);
                mail.Body += Environment.NewLine;
                mail.Body += Environment.NewLine;
                mail.Body += "This message is a PRIVATE communication. This message and all attachments are a private communication and may be confidential or protected by privilege. If you are not the intended recipient, you are hereby notified that any disclosure, copying, distribution or use of the information contained in or attached to this message is strictly prohibited. Please notify the sender of the delivery error by replying to this message, and then delete it from your system. Thank you";

                SmtpServer.Send(mail);

                ret = true;
            }

            return ret;
        }

    }
}
