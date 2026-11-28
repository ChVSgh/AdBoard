using System;
using System.Linq;
using System.Windows.Forms;
using ModelsSpace;
using ServicesSpace;

namespace WindowsFormsApp
{
    //модерация: жалобы, объявления, пользователи, категории (FR-10)
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
            UiHelper.SetupGrid(dgv_complaints, "№", "Объявление", "Причина", "Комментарий", "Автор жалобы",
                "Статус", "Решение", "Дата");
            UiHelper.SetupGrid(dgv_all, "№", "Название", "Автор", "Цена", "Статус", "Просмотры", "Дата");
            UiHelper.SetupGrid(dgv_users, "№", "Имя", "Email", "Роль", "Состояние", "Регистрация");
            UiHelper.SetupGrid(dgv_categories, "№", "Название", "Родитель");
            dgv_complaints.Columns[0].FillWeight = 20;
            dgv_all.Columns[0].FillWeight = 20;
            dgv_users.Columns[0].FillWeight = 20;
            dgv_categories.Columns[0].FillWeight = 20;
            UiHelper.AttachErrReset(tb_cat_name);

            bool isAdmin = Session.CurrentUser.Role == UserRole.Admin;
            tb_cat_name.Enabled = isAdmin;
            cb_cat_parent.Enabled = isAdmin;
            btn_cat_add.Enabled = isAdmin;

            btn_c_open.Click += btn_c_open_Click;
            btn_c_hide.Click += btn_c_hide_Click;
            btn_c_delete.Click += btn_c_delete_Click;
            btn_c_block.Click += btn_c_block_Click;
            btn_c_reject.Click += btn_c_reject_Click;
            btn_a_open.Click += btn_a_open_Click;
            btn_a_block.Click += btn_a_block_Click;
            btn_a_restore.Click += btn_a_restore_Click;
            btn_a_delete.Click += btn_a_delete_Click;
            btn_u_block.Click += btn_u_block_Click;
            btn_cat_add.Click += btn_cat_add_Click;
            LoadAll();
        }

        private void LoadAll()
        {
            LoadComplaints();
            LoadAds();
            LoadUsers();
            LoadCategories();
        }

        private void LoadComplaints()
        {
            dgv_complaints.Rows.Clear();
            foreach (Complaint c in Session.Moderation.GetComplaints())
            {
                Ad ad = Session.Ads.FindAd(c.AdId);
                UiHelper.AddRow(dgv_complaints, c, c.Id, ad == null ? "(удалено)" : ad.Title, c.Reason, c.Comment,
                    Session.Ads.GetUserName(c.FromUserId), Texts.ComplaintStatusText(c.Status), c.Resolution,
                    c.CreatedAt.ToString("dd.MM.yyyy HH:mm"));
            }
        }

        private void LoadAds()
        {
            dgv_all.Rows.Clear();
            foreach (Ad ad in Session.Db.Ads.OrderByDescending(a => a.CreatedAt))
            {
                UiHelper.AddRow(dgv_all, ad, ad.Id, ad.Title, Session.Ads.GetUserName(ad.AuthorId),
                    UiHelper.FormatPrice(ad.Price), Texts.StatusText(ad.Status), ad.Views,
                    ad.CreatedAt.ToString("dd.MM.yyyy"));
            }
        }

        private void LoadUsers()
        {
            dgv_users.Rows.Clear();
            foreach (User u in Session.Db.Users)
            {
                UiHelper.AddRow(dgv_users, u, u.Id, u.UserName, u.Email, Texts.RoleText(u.Role),
                    u.IsBlocked ? "Заблокирован" : "Активен", u.RegisteredAt.ToString("dd.MM.yyyy"));
            }
        }

        private void LoadCategories()
        {
            dgv_categories.Rows.Clear();
            cb_cat_parent.Items.Clear();
            cb_cat_parent.Items.Add(new ComboItem(0, "(категория верхнего уровня)"));
            foreach (Category cat in Session.Ads.GetCategoriesOrdered())
            {
                string parent = cat.ParentId == 0 ? "—" : Session.Ads.GetCategoryPath(cat.ParentId);
                UiHelper.AddRow(dgv_categories, cat, cat.Id, cat.Name, parent);
                if (cat.ParentId == 0)
                    cb_cat_parent.Items.Add(new ComboItem(cat.Id, cat.Name));
            }
            cb_cat_parent.SelectedIndex = 0;
        }

        private bool TryGetComplaint(out Complaint complaint)
        {
            complaint = UiHelper.GetSelectedTag<Complaint>(dgv_complaints);
            if (complaint != null) return true;
            UiHelper.ShowError("Выберите жалобу в списке");
            return false;
        }

        private void Resolve(ComplaintAction action, string confirmText)
        {
            Complaint complaint;
            if (!TryGetComplaint(out complaint)) return;
            if (confirmText != null && !UiHelper.Confirm(confirmText)) return;
            string err;
            if (!Session.Moderation.TryResolveComplaint(complaint, action, Session.CurrentUser, out err))
            {
                UiHelper.ShowError(err);
                return;
            }
            LoadAll();
        }

        private void btn_c_open_Click(object sender, EventArgs e)
        {
            Complaint complaint;
            if (!TryGetComplaint(out complaint)) return;
            Ad ad = Session.Ads.FindAd(complaint.AdId);
            if (ad == null)
            {
                UiHelper.ShowError("Объявление не найдено");
                return;
            }
            OpenAd(ad);
        }

        private void btn_c_hide_Click(object sender, EventArgs e)
        {
            Resolve(ComplaintAction.HideAd, null);
        }

        private void btn_c_delete_Click(object sender, EventArgs e)
        {
            Resolve(ComplaintAction.DeleteAd, "Удалить объявление, на которое поступила жалоба?");
        }

        private void btn_c_block_Click(object sender, EventArgs e)
        {
            Resolve(ComplaintAction.BlockAuthor, "Скрыть объявление и заблокировать его автора?");
        }

        private void btn_c_reject_Click(object sender, EventArgs e)
        {
            Resolve(ComplaintAction.Reject, null);
        }

        private void OpenAd(Ad ad)
        {
            using (var form = new AdForm(ad))
            {
                form.ShowDialog(this);
            }
            LoadAll();
        }

        private bool TryGetAd(out Ad ad)
        {
            ad = UiHelper.GetSelectedTag<Ad>(dgv_all);
            if (ad != null) return true;
            UiHelper.ShowError("Выберите объявление в списке");
            return false;
        }

        private void ChangeAdStatus(AdStatus status, string confirmText)
        {
            Ad ad;
            if (!TryGetAd(out ad)) return;
            if (confirmText != null && !UiHelper.Confirm(confirmText)) return;
            string err;
            if (!Session.Ads.TryChangeStatus(ad, status, Session.CurrentUser, out err))
            {
                UiHelper.ShowError(err);
                return;
            }
            LoadAll();
        }

        private void btn_a_open_Click(object sender, EventArgs e)
        {
            Ad ad;
            if (!TryGetAd(out ad)) return;
            OpenAd(ad);
        }

        private void btn_a_block_Click(object sender, EventArgs e)
        {
            ChangeAdStatus(AdStatus.Blocked, null);
        }

        private void btn_a_restore_Click(object sender, EventArgs e)
        {
            ChangeAdStatus(AdStatus.Active, null);
        }

        private void btn_a_delete_Click(object sender, EventArgs e)
        {
            ChangeAdStatus(AdStatus.Deleted, "Удалить выбранное объявление?");
        }

        private void btn_u_block_Click(object sender, EventArgs e)
        {
            User user = UiHelper.GetSelectedTag<User>(dgv_users);
            if (user == null)
            {
                UiHelper.ShowError("Выберите пользователя в списке");
                return;
            }
            string err;
            if (!Session.Moderation.TrySetUserBlocked(user, !user.IsBlocked, Session.CurrentUser, out err))
            {
                UiHelper.ShowError(err);
                return;
            }
            LoadUsers();
        }

        private void btn_cat_add_Click(object sender, EventArgs e)
        {
            if (!UiHelper.CheckRequired(tb_cat_name)) return;
            var parent = (ComboItem)cb_cat_parent.SelectedItem;
            string err;
            if (!Session.Moderation.TryAddCategory(tb_cat_name.Text, parent.Id, Session.CurrentUser, out err))
            {
                UiHelper.ShowError(err, tb_cat_name);
                return;
            }
            tb_cat_name.Clear();
            LoadCategories();
        }
    }
}
