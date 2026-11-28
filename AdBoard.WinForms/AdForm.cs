using System;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ModelsSpace;
using ServicesSpace;

namespace WindowsFormsApp
{
    //карточка объявления
    public partial class AdForm : Form
    {
        private readonly Ad _ad;
        private int _photoIndex;

        public AdForm(Ad ad)
        {
            _ad = ad;
            InitializeComponent();
            btn_prev.Click += btn_prev_Click;
            btn_next.Click += btn_next_Click;
            btn_write.Click += btn_write_Click;
            btn_favorite.Click += btn_favorite_Click;
            btn_complain.Click += btn_complain_Click;
            btn_edit.Click += btn_edit_Click;
            btn_sold.Click += btn_sold_Click;
            btn_delete.Click += btn_delete_Click;
            btn_block.Click += btn_block_Click;
            FormClosed += AdForm_FormClosed;
            //FR-12: просмотр считается, если карточку открыл не автор
            Session.Ads.RegisterView(_ad, Session.CurrentUser);
            FillCard();
        }

        private void FillCard()
        {
            User user = Session.CurrentUser;
            bool isAuthor = user != null && user.Id == _ad.AuthorId;
            bool isStaff = user != null && user.IsStaff();
            bool deleted = _ad.Status == AdStatus.Deleted;

            Text = _ad.Title;
            lbl_title.Text = _ad.Title;
            lbl_price.Text = UiHelper.FormatPrice(_ad.Price);
            var info = new StringBuilder();
            info.AppendLine("Категория: " + Session.Ads.GetCategoryPath(_ad.CategoryId));
            info.AppendLine("Город: " + _ad.City);
            info.AppendLine("Опубликовано: " + UiHelper.FormatDate(_ad.CreatedAt));
            info.AppendLine("Продавец: " + Session.Ads.GetUserName(_ad.AuthorId));
            if (_ad.Phone.Length > 0)
                info.AppendLine("Телефон: " + _ad.Phone);
            info.AppendLine("Просмотров: " + _ad.Views);
            info.AppendLine("Статус: " + Texts.StatusText(_ad.Status));
            lbl_info.Text = info.ToString();
            tb_description.Text = _ad.Description;
            ShowPhoto(_photoIndex);

            btn_write.Visible = !isAuthor;
            btn_favorite.Visible = !isAuthor;
            btn_complain.Visible = !isAuthor;
            if (user != null && !isAuthor)
                btn_favorite.Text = Session.Ads.IsFavorite(user.Id, _ad.Id) ? "Убрать из избранного" : "В избранное";
            else
                btn_favorite.Text = "В избранное";

            btn_edit.Visible = isAuthor && !deleted;
            btn_sold.Visible = isAuthor && !deleted;
            btn_delete.Visible = isAuthor && !deleted;
            btn_sold.Text = _ad.Status == AdStatus.Sold ? "Вернуть в активные" : "Отметить как проданное";
            btn_block.Visible = isStaff && !isAuthor && !deleted;
            btn_block.Text = _ad.Status == AdStatus.Blocked ? "Вернуть в активные" : "Скрыть объявление";

            //историю статусов видят только автор и модератор
            bool showHistory = isAuthor || isStaff;
            lbl_hist_title.Visible = showHistory;
            tb_history.Visible = showHistory;
            ClientSize = new Size(860, showHistory ? 640 : 490);
            var history = new StringBuilder();
            foreach (StatusRecord record in _ad.History)
                history.AppendLine(UiHelper.FormatDate(record.Date) + " — " + Texts.StatusText(record.Status));
            tb_history.Text = history.ToString();
        }

        private void ShowPhoto(int index)
        {
            if (pb_photo.Image != null)
            {
                pb_photo.Image.Dispose();
                pb_photo.Image = null;
            }
            int count = _ad.Photos.Count;
            btn_prev.Enabled = count > 1;
            btn_next.Enabled = count > 1;
            if (count == 0)
            {
                lbl_photo_info.Text = "Нет фото";
                return;
            }
            _photoIndex = (index % count + count) % count;
            pb_photo.Image = UiHelper.LoadPhoto(_ad.Photos[_photoIndex]);
            lbl_photo_info.Text = "Фото " + (_photoIndex + 1) + " из " + count;
        }

        private void btn_prev_Click(object sender, EventArgs e)
        {
            ShowPhoto(_photoIndex - 1);
        }

        private void btn_next_Click(object sender, EventArgs e)
        {
            ShowPhoto(_photoIndex + 1);
        }

        private void btn_write_Click(object sender, EventArgs e)
        {
            if (!Session.RequireLogin(this)) return;
            FillCard();
            if (Session.CurrentUser.Id == _ad.AuthorId)
            {
                UiHelper.ShowInfo("Это ваше объявление");
                return;
            }
            using (var form = new MessagesForm(_ad.Id, _ad.AuthorId))
            {
                form.ShowDialog(this);
            }
        }

        private void btn_favorite_Click(object sender, EventArgs e)
        {
            if (!Session.RequireLogin(this)) return;
            bool isFavorite;
            string err;
            if (!Session.Ads.TryToggleFavorite(Session.CurrentUser.Id, _ad.Id, out isFavorite, out err))
            {
                UiHelper.ShowError(err);
                return;
            }
            FillCard();
        }

        private void btn_complain_Click(object sender, EventArgs e)
        {
            if (!Session.RequireLogin(this)) return;
            using (var form = new ComplaintForm())
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;
                string err;
                if (!Session.Moderation.TryCreateComplaint(_ad, Session.CurrentUser, form.Reason, form.Comment, out err))
                {
                    UiHelper.ShowError(err);
                    return;
                }
            }
            UiHelper.ShowInfo("Жалоба отправлена", "Жалоба");
        }

        private void btn_edit_Click(object sender, EventArgs e)
        {
            using (var form = new AdEditForm(_ad))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    _photoIndex = 0;
                    FillCard();
                }
            }
        }

        private void ChangeStatus(AdStatus newStatus)
        {
            string err;
            if (!Session.Ads.TryChangeStatus(_ad, newStatus, Session.CurrentUser, out err))
            {
                UiHelper.ShowError(err);
                return;
            }
            FillCard();
        }

        private void btn_sold_Click(object sender, EventArgs e)
        {
            ChangeStatus(_ad.Status == AdStatus.Sold ? AdStatus.Active : AdStatus.Sold);
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            if (!UiHelper.Confirm("Удалить объявление «" + _ad.Title + "»?")) return;
            string err;
            if (!Session.Ads.TryChangeStatus(_ad, AdStatus.Deleted, Session.CurrentUser, out err))
            {
                UiHelper.ShowError(err);
                return;
            }
            UiHelper.ShowInfo("Объявление удалено");
            Close();
        }

        private void btn_block_Click(object sender, EventArgs e)
        {
            ChangeStatus(_ad.Status == AdStatus.Blocked ? AdStatus.Active : AdStatus.Blocked);
        }

        private void AdForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (pb_photo.Image != null)
            {
                pb_photo.Image.Dispose();
                pb_photo.Image = null;
            }
        }
    }
}
