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
    public partial class FormChangePassword : Form
    {
        private readonly ABUserLoginPass userloginpass = null;
        private readonly string username = "";

        public FormChangePassword(ABUserLoginPass userloginpass, string username)
        {
            InitializeComponent();

            this.userloginpass = userloginpass;
            this.username = username;

            textBox_currentpassword.PasswordChar = '*';
            textBox_newpassword.PasswordChar = '*';
            textBox_repeatpassword.PasswordChar = '*';
        }

        private void FormChangePassword_Load(object sender, EventArgs e)
        { }

        private void button_Close_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button_Change_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(textBox_currentpassword.Text))
            {
                MessageBox.Show("Current password can not be empty.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                string[] errors = new string[] { };
                if (!userloginpass.ChangePassword(username, textBox_currentpassword.Text, textBox_newpassword.Text, textBox_repeatpassword.Text, ref errors))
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
