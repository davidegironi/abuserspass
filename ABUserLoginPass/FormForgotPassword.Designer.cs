namespace AB.UserLogin
{
    partial class FormForgotPassword
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.textBox_repeatpassword = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.button_change = new System.Windows.Forms.Button();
            this.button_close = new System.Windows.Forms.Button();
            this.textBox_newpassword = new System.Windows.Forms.TextBox();
            this.textBox_passwordtoken = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.button_requestnewpassword = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.textBox_username2 = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.textBox_username = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // textBox_repeatpassword
            // 
            this.textBox_repeatpassword.Location = new System.Drawing.Point(114, 350);
            this.textBox_repeatpassword.Name = "textBox_repeatpassword";
            this.textBox_repeatpassword.Size = new System.Drawing.Size(120, 20);
            this.textBox_repeatpassword.TabIndex = 6;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 353);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(94, 13);
            this.label2.TabIndex = 48;
            this.label2.Text = "Repeat Password:";
            // 
            // button_change
            // 
            this.button_change.Location = new System.Drawing.Point(76, 387);
            this.button_change.Name = "button_change";
            this.button_change.Size = new System.Drawing.Size(75, 23);
            this.button_change.TabIndex = 7;
            this.button_change.Text = "Change";
            this.button_change.UseVisualStyleBackColor = true;
            this.button_change.Click += new System.EventHandler(this.button_change_Click);
            // 
            // button_close
            // 
            this.button_close.Location = new System.Drawing.Point(159, 387);
            this.button_close.Name = "button_close";
            this.button_close.Size = new System.Drawing.Size(75, 23);
            this.button_close.TabIndex = 8;
            this.button_close.Text = "Close";
            this.button_close.UseVisualStyleBackColor = true;
            this.button_close.Click += new System.EventHandler(this.button_close_Click);
            // 
            // textBox_newpassword
            // 
            this.textBox_newpassword.Location = new System.Drawing.Point(114, 324);
            this.textBox_newpassword.Name = "textBox_newpassword";
            this.textBox_newpassword.Size = new System.Drawing.Size(120, 20);
            this.textBox_newpassword.TabIndex = 5;
            // 
            // textBox_passwordtoken
            // 
            this.textBox_passwordtoken.Location = new System.Drawing.Point(114, 298);
            this.textBox_passwordtoken.Name = "textBox_passwordtoken";
            this.textBox_passwordtoken.Size = new System.Drawing.Size(120, 20);
            this.textBox_passwordtoken.TabIndex = 4;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(9, 327);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(81, 13);
            this.label5.TabIndex = 43;
            this.label5.Text = "New Password:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(9, 301);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(81, 13);
            this.label3.TabIndex = 42;
            this.label3.Text = "Change Token:";
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(222, 25);
            this.label1.TabIndex = 41;
            this.label1.Text = "Request New Password";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // button_requestnewpassword
            // 
            this.button_requestnewpassword.Location = new System.Drawing.Point(159, 153);
            this.button_requestnewpassword.Name = "button_requestnewpassword";
            this.button_requestnewpassword.Size = new System.Drawing.Size(75, 23);
            this.button_requestnewpassword.TabIndex = 2;
            this.button_requestnewpassword.Text = "Request";
            this.button_requestnewpassword.UseVisualStyleBackColor = true;
            this.button_requestnewpassword.Click += new System.EventHandler(this.button_requestnewpassword_Click);
            // 
            // label4
            // 
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(12, 192);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(222, 25);
            this.label4.TabIndex = 51;
            this.label4.Text = "Set New Password";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(9, 42);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(214, 65);
            this.label6.TabIndex = 52;
            this.label6.Text = "In order to set a new password you have to\r\nrequest a Change Token.\r\nIf you click" +
    " the \'Request\' button you will\r\nreceive the  Change Token by a notification\r\nema" +
    "il.";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(12, 226);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(202, 26);
            this.label7.TabIndex = 53;
            this.label7.Text = "User your Change Token here to set your\r\nnew password.";
            // 
            // textBox_username2
            // 
            this.textBox_username2.Location = new System.Drawing.Point(114, 272);
            this.textBox_username2.Name = "textBox_username2";
            this.textBox_username2.Size = new System.Drawing.Size(120, 20);
            this.textBox_username2.TabIndex = 3;
            this.textBox_username2.TextChanged += new System.EventHandler(this.textBox_username2_TextChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(9, 275);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(58, 13);
            this.label8.TabIndex = 54;
            this.label8.Text = "Username:";
            // 
            // textBox_username
            // 
            this.textBox_username.Location = new System.Drawing.Point(114, 120);
            this.textBox_username.Name = "textBox_username";
            this.textBox_username.Size = new System.Drawing.Size(120, 20);
            this.textBox_username.TabIndex = 1;
            this.textBox_username.TextChanged += new System.EventHandler(this.textBox_username_TextChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(9, 123);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(58, 13);
            this.label9.TabIndex = 56;
            this.label9.Text = "Username:";
            // 
            // FormForgotPassword
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(245, 422);
            this.Controls.Add(this.textBox_username);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.textBox_username2);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.button_requestnewpassword);
            this.Controls.Add(this.textBox_repeatpassword);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.button_change);
            this.Controls.Add(this.button_close);
            this.Controls.Add(this.textBox_newpassword);
            this.Controls.Add(this.textBox_passwordtoken);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximizeBox = false;
            this.MaximumSize = new System.Drawing.Size(261, 456);
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(261, 456);
            this.Name = "FormForgotPassword";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Forgot Password";
            this.Load += new System.EventHandler(this.FormForgotPassword_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox textBox_repeatpassword;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button_change;
        private System.Windows.Forms.Button button_close;
        private System.Windows.Forms.TextBox textBox_newpassword;
        private System.Windows.Forms.TextBox textBox_passwordtoken;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button_requestnewpassword;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox textBox_username2;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox textBox_username;
        private System.Windows.Forms.Label label9;
    }
}