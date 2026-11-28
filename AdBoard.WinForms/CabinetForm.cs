using System;
using System.Windows.Forms;
using ModelsSpace;
using ServicesSpace;

namespace WindowsFormsApp
{
    //личный кабинет: мои объявления и избранное
    public partial class CabinetForm : Form
    {
        public CabinetForm()
        {
            InitializeComponent();
            UiHelper.SetupGrid(dgv_my, "Название", "Цена", "Статус", "Просмотры", "Опубликовано");
            UiHelper.SetupGrid(dgv_fav, "Название", "Цена", "Город", "Статус");
            lbl_user.Text = Session.CurrentUser.UserName + " (" + Session.CurrentUser.Email + ")";
            btn_new.Click += btn_new_Click;
            btn_open.Click += btn_open_Click;
            btn_edit.Click += btn_edit_Click;
            btn_sold.Click += btn_sold_Click;
            btn_activate.Click += btn_activate_Click;
            btn_delete.Click += btn_delete_Click;
            btn_fav_open.Click += btn_fav_open_Click;
            btn_fav_remove.Click += btn_fav_remove_Click;
            dgv_my.CellDoubleClick += btn_open_Click;
            dgv_fav.CellDoubleClick += btn_fav_open_Click;
            LoadMy();
            LoadFav();
        }

        private void LoadMy()
        {
            dgv_my.Rows.Clear();
            foreach (Ad ad in Session.Ads.GetUserAds(Session.CurrentUser.Id))
            {
                UiHelper.AddRow(dgv_my, ad, ad.Title, UiHelper.FormatPrice(ad.Price), Texts.StatusText(ad.Status),
                    ad.Views, ad.CreatedAt.ToString("dd.MM.yyyy"));
            }
            lbl_stats.Text = Session.Ads.GetUserStats(Session.CurrentUser.Id);
        }

        private void LoadFav()
        {
            dgv_fav.Rows.Clear();
            foreach (Ad ad in Session.Ads.GetFavoriteAds(Session.CurrentUser.Id))
            {
                UiHelper.AddRow(dgv_fav, ad, ad.Title, UiHelper.FormatPrice(ad.Price), ad.City,
                    Texts.StatusText(ad.Status));
            }
        }

        private bool TryGetMyAd(out Ad ad)
        {
            ad = UiHelper.GetSelectedTag<Ad>(dgv_my);
            if (ad != null) return true;
            UiHelper.ShowError("Выберите объявление в списке");
            return false;
        }

        private void ChangeStatus(AdStatus newStatus)
        {
            Ad ad;
            if (!TryGetMyAd(out ad)) return;
            string err;
            if (!Session.Ads.TryChangeStatus(ad, newStatus, Session.CurrentUser, out err))
            {
                UiHelper.ShowError(err);
                return;
            }
            LoadMy();
        }

        private void btn_new_Click(object sender, EventArgs e)
        {
            using (var form = new AdEditForm())
            {
                form.ShowDialog(this);
            }
            LoadMy();
        }

        private void btn_open_Click(object sender, EventArgs e)
        {
            Ad ad;
            if (!TryGetMyAd(out ad)) return;
            using (var form = new AdForm(ad))
            {
                form.ShowDialog(this);
            }
            LoadMy();
        }

        private void btn_edit_Click(object sender, EventArgs e)
        {
            Ad ad;
            if (!TryGetMyAd(out ad)) return;
            using (var form = new AdEditForm(ad))
            {
                form.ShowDialog(this);
            }
            LoadMy();
        }

        private void btn_sold_Click(object sender, EventArgs e)
        {
            ChangeStatus(AdStatus.Sold);
        }

        private void btn_activate_Click(object sender, EventArgs e)
        {
            ChangeStatus(AdStatus.Active);
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            Ad ad;
            if (!TryGetMyAd(out ad)) return;
            if (!UiHelper.Confirm("Удалить объявление «" + ad.Title + "»?")) return;
            ChangeStatus(AdStatus.Deleted);
        }

        private void btn_fav_open_Click(object sender, EventArgs e)
        {
            Ad ad = UiHelper.GetSelectedTag<Ad>(dgv_fav);
            if (ad == null)
            {
                UiHelper.ShowError("Выберите объявление в списке");
                return;
            }
            using (var form = new AdForm(ad))
            {
                form.ShowDialog(this);
            }
            LoadFav();
        }

        private void btn_fav_remove_Click(object sender, EventArgs e)
        {
            Ad ad = UiHelper.GetSelectedTag<Ad>(dgv_fav);
            if (ad == null)
            {
                UiHelper.ShowError("Выберите объявление в списке");
                return;
            }
            bool isFavorite;
            string err;
            if (!Session.Ads.TryToggleFavorite(Session.CurrentUser.Id, ad.Id, out isFavorite, out err))
            {
                UiHelper.ShowError(err);
                return;
            }
            LoadFav();
        }
    }
}
