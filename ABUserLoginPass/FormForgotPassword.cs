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
    public partial class FormForgotPassword : Form
    {
        private readonly ABUserLoginPass userloginpass = null;
        private readonly string username = "";

        public FormForgotPassword(ABUserLoginPass userloginpass, string username)
        {
            InitializeComponent();

            this.userloginpass = userloginpass;
            this.username = username;
            
            textBox_newpassword.PasswordChar = '*';
            textBox_repeatpassword.PasswordChar = '*';

            textBox_username.Text = username;
        }
        
        private void FormForgotPassword_Load(object sender, EventArgs e)
        { }

        private void textBox_username_TextChanged(object sender, EventArgs e)
        {
            textBox_username2.Text = textBox_username.Text;
        }

        private void textBox_username2_TextChanged(object sender, EventArgs e)
        {
            textBox_username.Text = textBox_username2.Text;
        }

        private void button_requestnewpassword_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(textBox_username.Text))
            {
                MessageBox.Show("Username can not be empty.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (!userloginpass.UserExists(textBox_username.Text))
                {
                    MessageBox.Show(String.Format("User {0} does not exists.", textBox_username.Text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    if (!userloginpass.IsUserEnabled(textBox_username.Text))
                    {
                        MessageBox.Show(String.Format("User {0} is disabled.", textBox_username.Text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        if (!userloginpass.RequestNewPassword(textBox_username.Text))
                        {
                            MessageBox.Show("Error happens. Please contact your system administrator to request a new password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            MessageBox.Show("Request sucessfully set. You should receive an email which will contains the Change Token needed to set a new password. If this does not happens in a few minutes, please contact your system administrator.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            textBox_username.ReadOnly = true;
                            button_requestnewpassword.Enabled = false;
                        }
                    }
                }
            }
        }

        private void button_change_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(textBox_username.Text))
            {
                MessageBox.Show("Username can not be empty.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (String.IsNullOrEmpty(textBox_passwordtoken.Text))
            {
                MessageBox.Show("Change token can not be empty.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (String.IsNullOrEmpty(textBox_newpassword.Text))
            {
                MessageBox.Show("New password can not be empty.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (String.IsNullOrEmpty(textBox_repeatpassword.Text))
            {
                MessageBox.Show("Repeat password can not be empty.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (!userloginpass.UserExists(textBox_username.Text))
                {
                    MessageBox.Show(String.Format("User {0} does not exists.", textBox_username.Text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    if (!userloginpass.IsUserEnabled(textBox_username.Text))
                    {
                        MessageBox.Show(String.Format("User {0} is disabled.", textBox_username.Text), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    {
                        string[] errors = new string[] { };
                        if (!userloginpass.ChangePasswordFromRequest(textBox_username.Text, textBox_passwordtoken.Text, textBox_newpassword.Text, textBox_repeatpassword.Text, ref errors))
                        {
                            MessageBox.Show(String.Join("\n", errors), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        else
                        {
                            MessageBox.Show("Password successfully changed.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Close();
                        }
                    }
                }
            }
        }

        private void button_close_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
