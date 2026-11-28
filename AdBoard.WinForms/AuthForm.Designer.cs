namespace WindowsFormsApp
{
    partial class AuthForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tc_auth = new System.Windows.Forms.TabControl();
            this.tab_login = new System.Windows.Forms.TabPage();
            this.lbl_l_email = new System.Windows.Forms.Label();
            this.tb_login_email = new System.Windows.Forms.TextBox();
            this.lbl_l_pass = new System.Windows.Forms.Label();
            this.tb_login_password = new System.Windows.Forms.TextBox();
            this.btn_login = new System.Windows.Forms.Button();
            this.lbl_login_hint = new System.Windows.Forms.Label();
            this.tab_register = new System.Windows.Forms.TabPage();
            this.lbl_r_name = new System.Windows.Forms.Label();
            this.tb_reg_name = new System.Windows.Forms.TextBox();
            this.lbl_r_email = new System.Windows.Forms.Label();
            this.tb_reg_email = new System.Windows.Forms.TextBox();
            this.lbl_r_pass = new System.Windows.Forms.Label();
            this.tb_reg_password = new System.Windows.Forms.TextBox();
            this.lbl_r_pass2 = new System.Windows.Forms.Label();
            this.tb_reg_password2 = new System.Windows.Forms.TextBox();
            this.btn_register = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.tab_login.SuspendLayout();
            this.tc_auth.SuspendLayout();
            this.tab_register.SuspendLayout();
            // 
            // tc_auth
            // 
            this.tc_auth.Location = new System.Drawing.Point(12, 12);
            this.tc_auth.Name = "tc_auth";
            this.tc_auth.Size = new System.Drawing.Size(376, 346);
            this.tc_auth.TabIndex = 0;
            // 
            // tab_login
            // 
            this.tab_login.Name = "tab_login";
            this.tab_login.TabIndex = 0;
            this.tab_login.Text = "Вход";
            this.tab_login.Padding = new System.Windows.Forms.Padding(3);
            this.tab_login.BackColor = System.Drawing.Color.White;
            // 
            // lbl_l_email
            // 
            this.lbl_l_email.AutoSize = true;
            this.lbl_l_email.Location = new System.Drawing.Point(20, 24);
            this.lbl_l_email.Name = "lbl_l_email";
            this.lbl_l_email.TabIndex = 0;
            this.lbl_l_email.Text = "Email";
            // 
            // tb_login_email
            // 
            this.tb_login_email.Location = new System.Drawing.Point(20, 46);
            this.tb_login_email.Name = "tb_login_email";
            this.tb_login_email.Size = new System.Drawing.Size(320, 27);
            this.tb_login_email.TabIndex = 1;
            // 
            // lbl_l_pass
            // 
            this.lbl_l_pass.AutoSize = true;
            this.lbl_l_pass.Location = new System.Drawing.Point(20, 86);
            this.lbl_l_pass.Name = "lbl_l_pass";
            this.lbl_l_pass.TabIndex = 2;
            this.lbl_l_pass.Text = "Пароль";
            // 
            // tb_login_password
            // 
            this.tb_login_password.Location = new System.Drawing.Point(20, 108);
            this.tb_login_password.Name = "tb_login_password";
            this.tb_login_password.Size = new System.Drawing.Size(320, 27);
            this.tb_login_password.TabIndex = 3;
            this.tb_login_password.UseSystemPasswordChar = true;
            // 
            // btn_login
            // 
            this.btn_login.Location = new System.Drawing.Point(20, 160);
            this.btn_login.Name = "btn_login";
            this.btn_login.Size = new System.Drawing.Size(320, 36);
            this.btn_login.TabIndex = 4;
            this.btn_login.Text = "Войти";
            this.btn_login.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_login.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_login.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_login.ForeColor = System.Drawing.Color.White;
            this.btn_login.FlatAppearance.BorderSize = 0;
            this.btn_login.UseVisualStyleBackColor = false;
            // 
            // lbl_login_hint
            // 
            this.lbl_login_hint.AutoSize = true;
            this.lbl_login_hint.Location = new System.Drawing.Point(20, 212);
            this.lbl_login_hint.Name = "lbl_login_hint";
            this.lbl_login_hint.TabIndex = 5;
            this.lbl_login_hint.Text = "Нет аккаунта? Откройте вкладку «Регистрация».";
            this.lbl_login_hint.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            // 
            // tab_register
            // 
            this.tab_register.Name = "tab_register";
            this.tab_register.TabIndex = 1;
            this.tab_register.Text = "Регистрация";
            this.tab_register.Padding = new System.Windows.Forms.Padding(3);
            this.tab_register.BackColor = System.Drawing.Color.White;
            // 
            // lbl_r_name
            // 
            this.lbl_r_name.AutoSize = true;
            this.lbl_r_name.Location = new System.Drawing.Point(20, 14);
            this.lbl_r_name.Name = "lbl_r_name";
            this.lbl_r_name.TabIndex = 0;
            this.lbl_r_name.Text = "Имя пользователя";
            // 
            // tb_reg_name
            // 
            this.tb_reg_name.Location = new System.Drawing.Point(20, 36);
            this.tb_reg_name.Name = "tb_reg_name";
            this.tb_reg_name.Size = new System.Drawing.Size(320, 27);
            this.tb_reg_name.TabIndex = 1;
            // 
            // lbl_r_email
            // 
            this.lbl_r_email.AutoSize = true;
            this.lbl_r_email.Location = new System.Drawing.Point(20, 72);
            this.lbl_r_email.Name = "lbl_r_email";
            this.lbl_r_email.TabIndex = 2;
            this.lbl_r_email.Text = "Email";
            // 
            // tb_reg_email
            // 
            this.tb_reg_email.Location = new System.Drawing.Point(20, 94);
            this.tb_reg_email.Name = "tb_reg_email";
            this.tb_reg_email.Size = new System.Drawing.Size(320, 27);
            this.tb_reg_email.TabIndex = 3;
            // 
            // lbl_r_pass
            // 
            this.lbl_r_pass.AutoSize = true;
            this.lbl_r_pass.Location = new System.Drawing.Point(20, 130);
            this.lbl_r_pass.Name = "lbl_r_pass";
            this.lbl_r_pass.TabIndex = 4;
            this.lbl_r_pass.Text = "Пароль (не менее 6 символов)";
            // 
            // tb_reg_password
            // 
            this.tb_reg_password.Location = new System.Drawing.Point(20, 152);
            this.tb_reg_password.Name = "tb_reg_password";
            this.tb_reg_password.Size = new System.Drawing.Size(320, 27);
            this.tb_reg_password.TabIndex = 5;
            this.tb_reg_password.UseSystemPasswordChar = true;
            // 
            // lbl_r_pass2
            // 
            this.lbl_r_pass2.AutoSize = true;
            this.lbl_r_pass2.Location = new System.Drawing.Point(20, 188);
            this.lbl_r_pass2.Name = "lbl_r_pass2";
            this.lbl_r_pass2.TabIndex = 6;
            this.lbl_r_pass2.Text = "Повторите пароль";
            // 
            // tb_reg_password2
            // 
            this.tb_reg_password2.Location = new System.Drawing.Point(20, 210);
            this.tb_reg_password2.Name = "tb_reg_password2";
            this.tb_reg_password2.Size = new System.Drawing.Size(320, 27);
            this.tb_reg_password2.TabIndex = 7;
            this.tb_reg_password2.UseSystemPasswordChar = true;
            // 
            // btn_register
            // 
            this.btn_register.Location = new System.Drawing.Point(20, 256);
            this.btn_register.Name = "btn_register";
            this.btn_register.Size = new System.Drawing.Size(320, 36);
            this.btn_register.TabIndex = 8;
            this.btn_register.Text = "Зарегистрироваться";
            this.btn_register.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_register.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_register.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_register.ForeColor = System.Drawing.Color.White;
            this.btn_register.FlatAppearance.BorderSize = 0;
            this.btn_register.UseVisualStyleBackColor = false;
            // 
            // AuthForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.ClientSize = new System.Drawing.Size(400, 370);
            this.Controls.Add(this.tc_auth);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "AuthForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Вход в систему";
            this.tc_auth.Controls.Add(this.tab_login);
            this.tab_login.Controls.Add(this.lbl_l_email);
            this.tab_login.Controls.Add(this.tb_login_email);
            this.tab_login.Controls.Add(this.lbl_l_pass);
            this.tab_login.Controls.Add(this.tb_login_password);
            this.tab_login.Controls.Add(this.btn_login);
            this.tab_login.Controls.Add(this.lbl_login_hint);
            this.tc_auth.Controls.Add(this.tab_register);
            this.tab_register.Controls.Add(this.lbl_r_name);
            this.tab_register.Controls.Add(this.tb_reg_name);
            this.tab_register.Controls.Add(this.lbl_r_email);
            this.tab_register.Controls.Add(this.tb_reg_email);
            this.tab_register.Controls.Add(this.lbl_r_pass);
            this.tab_register.Controls.Add(this.tb_reg_password);
            this.tab_register.Controls.Add(this.lbl_r_pass2);
            this.tab_register.Controls.Add(this.tb_reg_password2);
            this.tab_register.Controls.Add(this.btn_register);
            this.tab_login.ResumeLayout(false);
            this.tab_login.PerformLayout();
            this.tc_auth.ResumeLayout(false);
            this.tab_register.ResumeLayout(false);
            this.tab_register.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TabControl tc_auth;
        private System.Windows.Forms.TabPage tab_login;
        private System.Windows.Forms.Label lbl_l_email;
        private System.Windows.Forms.TextBox tb_login_email;
        private System.Windows.Forms.Label lbl_l_pass;
        private System.Windows.Forms.TextBox tb_login_password;
        private System.Windows.Forms.Button btn_login;
        private System.Windows.Forms.Label lbl_login_hint;
        private System.Windows.Forms.TabPage tab_register;
        private System.Windows.Forms.Label lbl_r_name;
        private System.Windows.Forms.TextBox tb_reg_name;
        private System.Windows.Forms.Label lbl_r_email;
        private System.Windows.Forms.TextBox tb_reg_email;
        private System.Windows.Forms.Label lbl_r_pass;
        private System.Windows.Forms.TextBox tb_reg_password;
        private System.Windows.Forms.Label lbl_r_pass2;
        private System.Windows.Forms.TextBox tb_reg_password2;
        private System.Windows.Forms.Button btn_register;
    }
}
