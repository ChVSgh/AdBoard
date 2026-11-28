using System;
using System.Windows.Forms;
using ServicesSpace;

namespace WindowsFormsApp
{
    public partial class ComplaintForm : Form
    {
        public string Reason { get; private set; }
        public string Comment { get; private set; }

        public ComplaintForm()
        {
            InitializeComponent();
            cb_reason.Items.Clear();
            foreach (string reason in Texts.ComplaintReasons)
                cb_reason.Items.Add(reason);
            UiHelper.AttachErrReset(cb_reason);
            btn_send.Click += btn_send_Click;
        }

        private void btn_send_Click(object sender, EventArgs e)
        {
            if (cb_reason.SelectedIndex < 0)
            {
                UiHelper.ShowError("Выберите причину жалобы", cb_reason);
                return;
            }
            Reason = cb_reason.SelectedItem.ToString();
            Comment = tb_comment.Text.Trim();
            DialogResult = DialogResult.OK;
        }
    }
}
