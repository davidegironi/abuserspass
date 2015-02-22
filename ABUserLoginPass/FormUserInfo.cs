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
    public partial class FormUserInfo : Form
    {
        private readonly ABUserLoginPass userloginpass = null;
        private readonly string username = "";

        public FormUserInfo(ABUserLoginPass userloginpass, string username, string displayname)
        {
            InitializeComponent();

            this.userloginpass = userloginpass;
            this.username = username;

            textBox_username.Text = username;
            textBox_displayname.Text = displayname;

            button_close.Select();
        }

        private void FormUserInfo_Load(object sender, EventArgs e)
        { }

        private void button_close_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void button_changepassword_Click(object sender, EventArgs e)
        {
            new FormChangePassword(userloginpass, username).ShowDialog();
        }
    }
}
