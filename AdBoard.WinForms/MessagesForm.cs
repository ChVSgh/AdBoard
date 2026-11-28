using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using ModelsSpace;
using ServicesSpace;

namespace WindowsFormsApp
{
    //личные сообщения: слева диалоги (по объявлению и собеседнику), справа переписка
    public partial class MessagesForm : Form
    {
        private readonly User _user;
        private bool _loading;
        private int _currentAdId;
        private int _currentOtherId;

        public MessagesForm(int adId = 0, int otherUserId = 0)
        {
            InitializeComponent();
            _user = Session.CurrentUser;
            lb_dialogs.SelectedIndexChanged += lb_dialogs_SelectedIndexChanged;
            btn_send.Click += btn_send_Click;
            UiHelper.AttachErrReset(tb_message);
            LoadDialogs(adId, otherUserId);
        }

        private void LoadDialogs(int selectAdId, int selectOtherId)
        {
            List<DialogInfo> dialogs = Session.Messages.GetDialogs(_user.Id);
            //диалога с автором ещё нет - показываем пустой, чтобы можно было написать первым
            if (selectAdId != 0 && !dialogs.Any(d => d.AdId == selectAdId && d.OtherUserId == selectOtherId))
            {
                Ad ad = Session.Ads.FindAd(selectAdId);
                dialogs.Insert(0, new DialogInfo
                {
                    AdId = selectAdId,
                    OtherUserId = selectOtherId,
                    AdTitle = ad == null ? "" : ad.Title,
                    OtherUserName = Session.Ads.GetUserName(selectOtherId),
                    LastDate = DateTime.Now
                });
            }
            if (selectAdId != 0)
            {
                _currentAdId = selectAdId;
                _currentOtherId = selectOtherId;
            }
            _loading = true;
            lb_dialogs.Items.Clear();
            int selectedIndex = -1;
            foreach (DialogInfo d in dialogs)
            {
                int index = lb_dialogs.Items.Add(d);
                if (d.AdId == _currentAdId && d.OtherUserId == _currentOtherId)
                    selectedIndex = index;
            }
            if (selectedIndex < 0 && lb_dialogs.Items.Count > 0)
                selectedIndex = 0;
            lb_dialogs.SelectedIndex = selectedIndex;
            _loading = false;
            ShowChat();
        }

        private void AppendMessage(string header, string text, bool mine)
        {
            int start = rtb_chat.TextLength;
            rtb_chat.SelectionStart = start;
            rtb_chat.SelectionLength = 0;
            rtb_chat.SelectionColor = Color.Gray;
            rtb_chat.SelectionFont = new Font("Segoe UI", 8.5F);
            rtb_chat.AppendText(header + "\n");
            rtb_chat.SelectionColor = mine ? Color.FromArgb(37, 99, 235) : Color.Black;
            rtb_chat.SelectionFont = new Font("Segoe UI", 10F);
            rtb_chat.AppendText(text + "\n\n");
            rtb_chat.SelectionStart = start;
            rtb_chat.SelectionLength = rtb_chat.TextLength - start;
            rtb_chat.SelectionAlignment = mine ? HorizontalAlignment.Right : HorizontalAlignment.Left;
            rtb_chat.SelectionStart = rtb_chat.TextLength;
            rtb_chat.SelectionLength = 0;
        }

        private void ShowChat()
        {
            rtb_chat.Clear();
            var dialog = lb_dialogs.SelectedItem as DialogInfo;
            if (dialog == null)
            {
                lbl_chat.Text = "Выберите диалог";
                tb_message.Enabled = false;
                btn_send.Enabled = false;
                return;
            }
            _currentAdId = dialog.AdId;
            _currentOtherId = dialog.OtherUserId;
            lbl_chat.Text = dialog.AdTitle + " — " + dialog.OtherUserName;
            tb_message.Enabled = true;
            btn_send.Enabled = true;
            foreach (ChatMessage m in Session.Messages.GetMessages(dialog.AdId, _user.Id, dialog.OtherUserId))
            {
                bool mine = m.FromUserId == _user.Id;
                string who = mine ? "Вы" : dialog.OtherUserName;
                AppendMessage(who + ", " + UiHelper.FormatDate(m.SentAt), m.Text, mine);
            }
            rtb_chat.ScrollToCaret();
            //открытие диалога помечает входящие сообщения прочитанными
            Session.Messages.MarkRead(dialog.AdId, _user.Id, dialog.OtherUserId);
            if (dialog.UnreadCount > 0)
            {
                dialog.UnreadCount = 0;
                _loading = true;
                lb_dialogs.Items[lb_dialogs.SelectedIndex] = dialog;
                _loading = false;
            }
        }

        private void lb_dialogs_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_loading) return;
            ShowChat();
        }

        private void btn_send_Click(object sender, EventArgs e)
        {
            var dialog = lb_dialogs.SelectedItem as DialogInfo;
            if (dialog == null) return;
            Ad ad = Session.Ads.FindAd(dialog.AdId);
            string err;
            if (!Session.Messages.TrySend(ad, _user, dialog.OtherUserId, tb_message.Text, out err))
            {
                UiHelper.ShowError(err, tb_message);
                return;
            }
            tb_message.Clear();
            LoadDialogs(dialog.AdId, dialog.OtherUserId);
        }
    }
}
