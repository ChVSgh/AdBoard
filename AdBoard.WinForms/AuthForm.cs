using System;
using System.Windows.Forms;
using ModelsSpace;

namespace WindowsFormsApp
{
    public partial class AuthForm : Form
    {
        public User LoggedUser { get; private set; }

        public AuthForm()
        {
            InitializeComponent();
            AcceptButton = btn_login;
            UiHelper.AttachErrReset(tb_login_email, tb_login_password,
                tb_reg_name, tb_reg_email, tb_reg_password, tb_reg_password2);
            btn_login.Click += btn_login_Click;
            btn_register.Click += btn_register_Click;
            tc_auth.SelectedIndexChanged += tc_auth_SelectedIndexChanged;
        }

        private void tc_auth_SelectedIndexChanged(object sender, EventArgs e)
        {
            AcceptButton = tc_auth.SelectedTab == tab_login ? btn_login : btn_register;
        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            if (!UiHelper.CheckRequired(tb_login_email, tb_login_password)) return;
            User user;
            string err;
            if (!Session.Auth.TryLogin(tb_login_email.Text, tb_login_password.Text, out user, out err))
            {
                UiHelper.ShowError(err, tb_login_password);
                return;
            }
            LoggedUser = user;
            DialogResult = DialogResult.OK;
        }

        private void btn_register_Click(object sender, EventArgs e)
        {
            if (!UiHelper.CheckRequired(tb_reg_name, tb_reg_email, tb_reg_password, tb_reg_password2)) return;
            User user;
            string err;
            if (!Session.Auth.TryRegister(tb_reg_name.Text, tb_reg_email.Text, tb_reg_password.Text,
                    tb_reg_password2.Text, out user, out err))
            {
                Control target = tb_reg_email;
                if (err.StartsWith("Пароль") || err.StartsWith("Пароли"))
                    target = tb_reg_password;
                UiHelper.ShowError(err, target);
                return;
            }
            //после регистрации пользователь сразу входит в систему
            LoggedUser = user;
            DialogResult = DialogResult.OK;
        }
    }
}
