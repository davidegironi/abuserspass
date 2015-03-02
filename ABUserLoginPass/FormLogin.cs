#region License
// Copyright (c) 2015 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Windows.Forms;

namespace AB.UserLogin
{
    public partial class FormLogin : Form
    {
        private readonly ABUserLoginPass userloginpass = null;

        public int id = -1;
        public string username = "";
        public string displayname = "";
        public string logUsername = "";

        public FormLogin(ABUserLoginPass userloginpass)
        {
            InitializeComponent();

            this.userloginpass = userloginpass;
            
            DialogResult = DialogResult.Cancel;

            label_messages.Text = "";
            textBox_password.PasswordChar = '*';
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
            //set form focussed
            this.TopMost = true;
            this.TopMost = false;
            this.Activate();

            textBox_username.Select();
        }

        private void button_close_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;

            Close();
        }

        private void button_login_Click(object sender, EventArgs e)
        {
            label_messages.Text = "";
            if (String.IsNullOrEmpty(textBox_username.Text))
            {
                label_messages.Text = "Username can not be empty.";
            }
            else if (String.IsNullOrEmpty(textBox_password.Text))
            {
                label_messages.Text = "Password can not be empty.";
            }
            else
            {
                if (!userloginpass.UserExists(textBox_username.Text))
                {
                    label_messages.Text = String.Format("User {0} does not exists.", textBox_username.Text);
                }
                else
                {
                    if (!userloginpass.IsUserEnabled(textBox_username.Text))
                    {
                        label_messages.Text = String.Format("User {0} is disabled.", textBox_username.Text);
                    }
                    else
                    {
                        if (!userloginpass.Login(textBox_username.Text, textBox_password.Text))
                        {
                            int numWrongLogin = userloginpass.GetNumWrongLogin(textBox_username.Text);
                            if (numWrongLogin != -1)
                            {
                                label_messages.Text = String.Format("Failed login. You have {0} attempts remaining before user account will be disabled.", ABUserLoginPass.MaxNumWrongLogin - numWrongLogin);
                            }
                            else
                            {
                                label_messages.Text = "Can not login.";
                            }
                        }
                        else
                        {
                            DialogResult = DialogResult.OK;

                            id = userloginpass.GetUserId(textBox_username.Text);
                            username = userloginpass.GetUsername(textBox_username.Text);
                            displayname = userloginpass.GetName(textBox_username.Text);
                            logUsername = userloginpass.GetUsername(textBox_username.Text);

                            if (userloginpass.GetChangePasswordAtFirstLogin(textBox_username.Text))
                            {
                                if (MessageBox.Show("You should change your password. Click Yes to continue and change your password, No to close this alert.", "Info", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                                {
                                    new FormChangePassword(userloginpass, username).ShowDialog();
                                }
                            }

                            Close();
                        }
                    }
                }
            }
        }

        private void button_forgotpassword_Click(object sender, EventArgs e)
        {
            new FormForgotPassword(userloginpass, textBox_username.Text).ShowDialog();
        }
        
        private void textBox_username_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                textBox_password.Select();
            }
        }

        private void textBox_password_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                button_login.Select();
                button_login_Click(sender, e);
            }
        }
    }
}
