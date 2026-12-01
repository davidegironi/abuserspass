#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.UsersPass.Model;
#if NETFRAMEWORK
using AB.UsersPass.Model.Entity;
#else
using AB.UsersPass.Model.Entity.Models;
#endif
using AB.UsersPass.Model.Helpers;
using NCrontab;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net.Mail;

namespace AB.UsersPass.Service
{
#if NETFRAMEWORK
    public class ServiceWorker
#else
    public class ServiceWorker : AB.Service.ABServiceBase
#endif
    {
        private readonly log4net.ILog log = null;

        private ABUsersPassModel userspasspmodel = new ABUsersPassModel(true);

        private readonly string SMTP_host = "";
        private readonly int SMTP_port = 0;
        private readonly string SMTP_from = "";
        private readonly string SMTP_username = "";
        private readonly string SMTP_password = "";
        private readonly bool SMTP_enablessl = false;

        private readonly string Mail_RequestNewPassword_Subject = "";
        private readonly string Mail_RequestNewPassword_Text = "";

        private readonly string Mail_AddUserConfirm_Subject = "";
        private readonly string Mail_AddUserConfirm_Text = "";

        private DateTime purgeExtraNextOccurrence = DateTime.Now;
        private readonly string purgeExtraCronTab = "";

        private DateTime removeUserAccountNotConfirmedNextOccurrence = DateTime.Now;
        private readonly string removeUserAccountNotConfirmedCronTab = "";

        public ServiceWorker()
        {
            //set current working directory and load logger files
            Directory.SetCurrentDirectory(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location));
            log4net.Config.XmlConfigurator.Configure(new FileInfo("Config.log4net"));
            log = log4net.LogManager.GetLogger("MainLogger");

            SMTP_host = ConfigurationManager.AppSettings["SMTP_host"];
            SMTP_port = Convert.ToInt16(ConfigurationManager.AppSettings["SMTP_port"]);
            SMTP_from = ConfigurationManager.AppSettings["SMTP_from"];
            SMTP_username = ConfigurationManager.AppSettings["SMTP_username"];
            SMTP_password = ConfigurationManager.AppSettings["SMTP_password"];
            SMTP_enablessl = Convert.ToBoolean(ConfigurationManager.AppSettings["SMTP_enablessl"]);

            Mail_RequestNewPassword_Subject = ConfigurationManager.AppSettings["Mail_RequestNewPassword_Subject"];
            Mail_RequestNewPassword_Text = ConfigurationManager.AppSettings["Mail_RequestNewPassword_Text"];

            Mail_AddUserConfirm_Subject = ConfigurationManager.AppSettings["Mail_AddUserConfirm_Subject"];
            Mail_AddUserConfirm_Text = ConfigurationManager.AppSettings["Mail_AddUserConfirm_Text"];

            purgeExtraCronTab = ConfigurationManager.AppSettings["purgeExtraCronTab"];

            removeUserAccountNotConfirmedCronTab = ConfigurationManager.AppSettings["removeUserAccountNotConfirmedCronTab"];

#if !NETFRAMEWORK
            ServiceManager = new AB.Service.ABServiceManager(60, Do);
#endif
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

            try
            {
                DoSendAddUserConfirmRequestMail();
            }
            catch
            {
                log.Error("Error: exception happens computing add user confirm sender.");
            }

            if (purgeExtraNextOccurrence < DateTime.Now || purgeExtraNextOccurrence == null)
            {
                CrontabSchedule c = CrontabSchedule.Parse(purgeExtraCronTab);
                purgeExtraNextOccurrence = c.GetNextOccurrence(DateTime.Now, DateTime.Now.AddYears(1));

                try
                {
                    DoPurgeExtra();
                }
                catch
                {
                    log.Error("Error: exception happens computing purge.");
                }
            }

            if (removeUserAccountNotConfirmedNextOccurrence < DateTime.Now || removeUserAccountNotConfirmedNextOccurrence == null)
            {
                CrontabSchedule c = CrontabSchedule.Parse(removeUserAccountNotConfirmedCronTab);
                removeUserAccountNotConfirmedNextOccurrence = c.GetNextOccurrence(DateTime.Now, DateTime.Now.AddYears(1));

                try
                {
                    DoRemoveUserAccountNotConfirmed();
                }
                catch
                {
                    log.Error("Error: exception happens computing the remov of not confirmed accounts.");
                }
            }
        }

        /// <summary>
        /// Purge old extras
        /// </summary>
        public void DoPurgeExtra()
        {
            log.Info("Purge old logs");

            userspasspmodel.PassUsersExtra.Purge();
        }

        /// <summary>
        /// Remove user account not confimed
        /// </summary>
        public void DoRemoveUserAccountNotConfirmed()
        {
            log.Info("Remove user account not confirmed");

            DateTime purgeDate = DateTime.Now.Date.AddDays(ABUserPassExtraKeys.AddUserConfirmWaitPurgeDays);
            List<int> passusers_idToRemove = new List<int>();
            foreach (ugp_passusersextra passusersextra in userspasspmodel.PassUsersExtra.List(r => r.passusersextra_key == ABUserPassExtraKeys.AddUserConfirmWaitKey && r.passusersextra_datetime.Date <= purgeDate.Date))
            {
                if (!passusers_idToRemove.Contains(passusersextra.passusers_id))
                    passusers_idToRemove.Add(passusersextra.passusers_id);
            }
            foreach (int passusers_id in passusers_idToRemove)
            {
                ugp_passusers passusers = userspasspmodel.PassUsers.Find(passusers_id);
                if (passusers != null)
                {
                    log.Info("Removing user \"" + passusers.users_id + "\"");

                    try
                    {
                        userspasspmodel.PassUsers.RemoveWithUser(passusers);
                    }
                    catch (Exception ex)
                    {
                        log.Error("Error: removing user \"" + passusers.users_id + "\". " + ex.Message);
                    }
                }
            }
        }

        /// <summary>
        /// Send add user confirm request mail
        /// </summary>
        public void DoSendAddUserConfirmRequestMail()
        {
            log.Info("Add user request mail");

            foreach (ugp_passusersextra passusersextra in userspasspmodel.PassUsersExtra.List(r => r.passusersextra_key == ABUserPassExtraKeys.AddUserConfirmKey))
            {
                try
                {
                    ugp_passusers passusers = userspasspmodel.PassUsers.Find(passusersextra.passusers_id);
                    if (passusers != null)
                    {
                        if (SendAddUserConfimMail(new string[] { passusers.passusers_email }, passusersextra.passusersextra_value))
                        {
                            log.Info("Request new password mail sent for user \"" + passusers.users_id + "\"");

                            try
                            {
                                userspasspmodel.PassUsersExtra.UpdateAddUserConfirmToWait(passusers.passusers_id);
                            }
                            catch
                            {
                                log.Error("Error updating add user confirm to wait status for user \"" + passusers.users_id + "\"");
                            }
                        }
                        else
                        {
                            log.Error("Error: sending add user confirm mail for user \"" + passusers.users_id + "\"");
                        }
                    }
                    else
                    {
                        log.Error("Error: finding add user confirm token for user \"" + passusers.users_id + "\"");
                    }
                }
                catch (Exception ex)
                {
                    log.Error("Error: sending add user confirm mail. " + ex.Message);
                }
            }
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
                        ugp_passusersextra passusersextrat = userspasspmodel.PassUsersExtra.FirstOrDefault(r => r.passusers_id == passusers.passusers_id && r.passusersextra_key == ABUserPassExtraKeys.RequestNewPasswordTokenKey);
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

        /// <summary>
        /// Send an add user confirm email
        /// </summary>
        /// <param name="destmailList"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        private bool SendAddUserConfimMail(string[] destmailList, string token)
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
                mail.Subject = Mail_AddUserConfirm_Subject;
                mail.Body += Environment.NewLine;
                mail.Body += String.Format(Mail_AddUserConfirm_Text, token);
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
