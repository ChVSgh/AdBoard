using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using ModelsSpace;
using ServicesSpace;

namespace WindowsFormsApp
{
    public partial class MainForm : Form
    {
        //соответствие пунктов списка "Дата публикации" количеству дней
        private readonly int[] _periodDays = { 0, 1, 7, 30 };

        public MainForm()
        {
            InitializeComponent();
            UiHelper.SetupGrid(dgv_ads, "Название", "Цена", "Город", "Категория", "Дата", "Просмотры");
            InitFilterControls();
            UiHelper.AttachErrReset(tb_price_from, tb_price_to);
            btn_search.Click += btn_apply_Click;
            btn_apply.Click += btn_apply_Click;
            btn_reset.Click += btn_reset_Click;
            btn_open.Click += btn_open_Click;
            dgv_ads.CellDoubleClick += dgv_ads_CellDoubleClick;
            btn_login.Click += btn_login_Click;
            btn_add.Click += btn_add_Click;
            btn_cabinet.Click += btn_cabinet_Click;
            btn_messages.Click += btn_messages_Click;
            btn_notify.Click += btn_notify_Click;
            btn_admin.Click += btn_admin_Click;
            Activated += MainForm_Activated;
            Load += MainForm_Load;
        }

        private void InitFilterControls()
        {
            ReloadCategories();
            cb_period.Items.Clear();
            cb_period.Items.Add("Любая дата");
            cb_period.Items.Add("За сутки");
            cb_period.Items.Add("За 7 дней");
            cb_period.Items.Add("За 30 дней");
            cb_period.SelectedIndex = 0;
            cb_sort.Items.Clear();
            cb_sort.Items.Add("Сначала новые");
            cb_sort.Items.Add("Цена по возрастанию");
            cb_sort.Items.Add("Цена по убыванию");
            cb_sort.SelectedIndex = 0;
        }

        private void ReloadCategories()
        {
            int selectedId = 0;
            var current = cb_category.SelectedItem as ComboItem;
            if (current != null) selectedId = current.Id;
            cb_category.Items.Clear();
            cb_category.Items.Add(new ComboItem(0, "Все категории"));
            foreach (Category cat in Session.Ads.GetCategoriesOrdered())
                cb_category.Items.Add(new ComboItem(cat.Id, cat.ParentId == 0 ? cat.Name : "     " + cat.Name));
            cb_category.SelectedIndex = 0;
            for (int i = 0; i < cb_category.Items.Count; i++)
            {
                if (((ComboItem)cb_category.Items[i]).Id == selectedId)
                    cb_category.SelectedIndex = i;
            }
        }

        private void RefreshHeader()
        {
            User user = Session.CurrentUser;
            if (user == null)
            {
                lbl_user.Text = "Вы не вошли (гость)";
                btn_login.Text = "Войти";
                btn_notify.Text = "Уведомления";
                btn_admin.Visible = false;
                return;
            }
            lbl_user.Text = user.UserName + " · " + Texts.RoleText(user.Role);
            btn_login.Text = "Выйти";
            btn_notify.Text = "Уведомления (" + Session.Ads.GetUnreadNotifications(user.Id).Count + ")";
            btn_admin.Visible = user.IsStaff();
        }

        private bool TryBuildFilter(out AdFilter filter)
        {
            filter = new AdFilter();
            UiHelper.RestoreDefaultBackColor(tb_price_from);
            UiHelper.RestoreDefaultBackColor(tb_price_to);
            filter.Query = tb_search.Text.Trim();
            var cat = cb_category.SelectedItem as ComboItem;
            filter.CategoryId = cat == null ? 0 : cat.Id;
            if (tb_price_from.Text.Trim().Length > 0)
            {
                decimal from;
                if (!UiHelper.TryReadDecimal(tb_price_from, "цена от", out from)) return false;
                if (from < 0)
                {
                    UiHelper.ShowError("Цена не может быть отрицательной", tb_price_from);
                    return false;
                }
                filter.PriceFrom = from;
            }
            if (tb_price_to.Text.Trim().Length > 0)
            {
                decimal to;
                if (!UiHelper.TryReadDecimal(tb_price_to, "цена до", out to)) return false;
                if (to < 0)
                {
                    UiHelper.ShowError("Цена не может быть отрицательной", tb_price_to);
                    return false;
                }
                filter.PriceTo = to;
            }
            filter.City = tb_city.Text.Trim();
            filter.DaysBack = _periodDays[cb_period.SelectedIndex];
            filter.Sort = (AdSortMode)cb_sort.SelectedIndex;
            string err;
            if (!Session.Ads.TryCheckFilter(filter, out err))
            {
                UiHelper.ShowError(err, tb_price_from);
                return false;
            }
            return true;
        }

        private void LoadAds()
        {
            AdFilter filter;
            if (!TryBuildFilter(out filter)) return;
            List<Ad> list = Session.Ads.Search(filter);
            dgv_ads.Rows.Clear();
            foreach (Ad ad in list)
            {
                UiHelper.AddRow(dgv_ads, ad, ad.Title, UiHelper.FormatPrice(ad.Price), ad.City,
                    Session.Ads.GetCategoryPath(ad.CategoryId), ad.CreatedAt.ToString("dd.MM.yyyy"), ad.Views);
            }
            if (list.Count == 0)
            {
                lbl_count.Text = "Объявления не найдены";
                lbl_count.ForeColor = Color.Firebrick;
            }
            else
            {
                lbl_count.Text = "Найдено объявлений: " + list.Count;
                lbl_count.ForeColor = Color.FromArgb(55, 65, 81);
            }
        }

        private void OpenAd(Ad ad)
        {
            using (var form = new AdForm(ad))
            {
                form.ShowDialog(this);
            }
            LoadAds();
            RefreshHeader();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            RefreshHeader();
            LoadAds();
        }

        private void MainForm_Activated(object sender, EventArgs e)
        {
            RefreshHeader();
        }

        private void btn_apply_Click(object sender, EventArgs e)
        {
            LoadAds();
        }

        private void btn_reset_Click(object sender, EventArgs e)
        {
            tb_search.Text = "";
            tb_price_from.Text = "";
            tb_price_to.Text = "";
            tb_city.Text = "";
            cb_category.SelectedIndex = 0;
            cb_period.SelectedIndex = 0;
            cb_sort.SelectedIndex = 0;
            UiHelper.RestoreDefaultBackColor(tb_price_from);
            UiHelper.RestoreDefaultBackColor(tb_price_to);
            LoadAds();
        }

        private void btn_open_Click(object sender, EventArgs e)
        {
            Ad ad = UiHelper.GetSelectedTag<Ad>(dgv_ads);
            if (ad == null)
            {
                UiHelper.ShowError("Выберите объявление в списке");
                return;
            }
            OpenAd(ad);
        }

        private void dgv_ads_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            Ad ad = dgv_ads.Rows[e.RowIndex].Tag as Ad;
            if (ad != null) OpenAd(ad);
        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            if (Session.CurrentUser != null)
                Session.CurrentUser = null;
            else
                Session.ShowAuth(this);
            RefreshHeader();
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            if (!Session.RequireLogin(this)) return;
            RefreshHeader();
            using (var form = new AdEditForm())
            {
                form.ShowDialog(this);
            }
            LoadAds();
        }

        private void btn_cabinet_Click(object sender, EventArgs e)
        {
            if (!Session.RequireLogin(this)) return;
            RefreshHeader();
            using (var form = new CabinetForm())
            {
                form.ShowDialog(this);
            }
            LoadAds();
            RefreshHeader();
        }

        private void btn_messages_Click(object sender, EventArgs e)
        {
            if (!Session.RequireLogin(this)) return;
            RefreshHeader();
            using (var form = new MessagesForm())
            {
                form.ShowDialog(this);
            }
            RefreshHeader();
        }

        private void btn_notify_Click(object sender, EventArgs e)
        {
            if (!Session.RequireLogin(this)) return;
            User user = Session.CurrentUser;
            List<Notification> unread = Session.Ads.GetUnreadNotifications(user.Id);
            if (unread.Count == 0)
            {
                UiHelper.ShowInfo("Новых уведомлений нет", "Уведомления");
                RefreshHeader();
                return;
            }
            var lines = new List<string>();
            foreach (Notification n in unread)
                lines.Add(UiHelper.FormatDate(n.CreatedAt) + " — " + n.Text);
            UiHelper.ShowInfo(string.Join("\n\n", lines), "Уведомления");
            string err;
            if (!Session.Ads.TryMarkNotificationsRead(user.Id, out err))
                UiHelper.ShowError(err);
            RefreshHeader();
        }

        private void btn_admin_Click(object sender, EventArgs e)
        {
            if (Session.CurrentUser == null || !Session.CurrentUser.IsStaff()) return;
            using (var form = new AdminForm())
            {
                form.ShowDialog(this);
            }
            ReloadCategories();
            LoadAds();
        }
    }
}
