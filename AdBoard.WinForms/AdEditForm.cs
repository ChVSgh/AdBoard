using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using ModelsSpace;

namespace WindowsFormsApp
{
    //создание и редактирование объявления
    public partial class AdEditForm : Form
    {
        private readonly Ad _editAd;
        private readonly List<string> _photos = new List<string>();

        public AdEditForm(Ad editAd = null)
        {
            InitializeComponent();
            _editAd = editAd;
            FillCategories();
            UiHelper.AttachErrReset(tb_title, cb_category, tb_price, tb_city, tb_description);
            btn_add_photo.Click += btn_add_photo_Click;
            btn_remove_photo.Click += btn_remove_photo_Click;
            lb_photos.SelectedIndexChanged += lb_photos_SelectedIndexChanged;
            chk_no_photo.CheckedChanged += chk_no_photo_CheckedChanged;
            btn_publish.Click += btn_publish_Click;
            btn_cancel.Click += btn_cancel_Click;
            FormClosed += AdEditForm_FormClosed;
            if (_editAd != null)
                LoadAd();
        }

        private void FillCategories()
        {
            cb_category.Items.Clear();
            foreach (Category cat in Session.Ads.GetCategoriesOrdered())
                cb_category.Items.Add(new ComboItem(cat.Id, Session.Ads.GetCategoryPath(cat.Id)));
        }

        private void LoadAd()
        {
            Text = "Редактировать объявление";
            btn_publish.Text = "Сохранить";
            tb_title.Text = _editAd.Title;
            tb_description.Text = _editAd.Description;
            tb_price.Text = _editAd.Price.ToString("0.##", CultureInfo.CurrentCulture);
            tb_city.Text = _editAd.City;
            tb_phone.Text = _editAd.Phone;
            for (int i = 0; i < cb_category.Items.Count; i++)
            {
                if (((ComboItem)cb_category.Items[i]).Id == _editAd.CategoryId)
                    cb_category.SelectedIndex = i;
            }
            _photos.AddRange(_editAd.Photos);
            RefreshPhotos();
            if (_photos.Count == 0)
                chk_no_photo.Checked = true;
            UiHelper.RestoreDefaultBackColor(tb_title);
            UiHelper.RestoreDefaultBackColor(cb_category);
            UiHelper.RestoreDefaultBackColor(tb_price);
            UiHelper.RestoreDefaultBackColor(tb_city);
            UiHelper.RestoreDefaultBackColor(tb_description);
        }

        private void ClearPreview()
        {
            if (pb_preview.Image != null)
            {
                pb_preview.Image.Dispose();
                pb_preview.Image = null;
            }
        }

        private void RefreshPhotos()
        {
            lb_photos.Items.Clear();
            for (int i = 0; i < _photos.Count; i++)
                lb_photos.Items.Add("Фото " + (i + 1));
            ClearPreview();
            if (_photos.Count > 0)
                lb_photos.SelectedIndex = 0;
        }

        private void lb_photos_SelectedIndexChanged(object sender, EventArgs e)
        {
            ClearPreview();
            if (lb_photos.SelectedIndex < 0) return;
            pb_preview.Image = UiHelper.LoadPhoto(_photos[lb_photos.SelectedIndex]);
        }

        private void chk_no_photo_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_no_photo.Checked)
            {
                _photos.Clear();
                RefreshPhotos();
            }
            btn_add_photo.Enabled = !chk_no_photo.Checked;
            btn_remove_photo.Enabled = !chk_no_photo.Checked;
        }

        private void btn_add_photo_Click(object sender, EventArgs e)
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Filter = "Изображения (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
                dialog.Multiselect = true;
                if (dialog.ShowDialog() != DialogResult.OK) return;
                foreach (string path in dialog.FileNames)
                {
                    string storedName;
                    string err;
                    if (!Session.Ads.TryCopyPhoto(path, _photos.Count, out storedName, out err))
                    {
                        UiHelper.ShowError(err);
                        break;
                    }
                    _photos.Add(storedName);
                }
            }
            RefreshPhotos();
        }

        private void btn_remove_photo_Click(object sender, EventArgs e)
        {
            if (lb_photos.SelectedIndex < 0)
            {
                UiHelper.ShowError("Выберите фото в списке");
                return;
            }
            _photos.RemoveAt(lb_photos.SelectedIndex);
            RefreshPhotos();
        }

        private void btn_publish_Click(object sender, EventArgs e)
        {
            if (!UiHelper.CheckRequired(tb_title, cb_category, tb_price, tb_city, tb_description)) return;
            decimal price;
            if (!UiHelper.TryReadDecimal(tb_price, "цена", out price)) return;
            if (price < 0)
            {
                UiHelper.ShowError("Цена не может быть отрицательной", tb_price);
                return;
            }
            if (_photos.Count == 0 && !chk_no_photo.Checked)
            {
                UiHelper.ShowError("Добавьте фото или отметьте «Без фото»");
                return;
            }
            var category = (ComboItem)cb_category.SelectedItem;
            var ad = new Ad
            {
                Id = _editAd == null ? 0 : _editAd.Id,
                Title = tb_title.Text.Trim(),
                Description = tb_description.Text.Trim(),
                CategoryId = category.Id,
                Price = price,
                City = tb_city.Text.Trim(),
                Phone = tb_phone.Text.Trim(),
                Photos = new List<string>(_photos)
            };
            string err;
            if (!Session.Ads.TrySaveAd(ad, Session.CurrentUser, chk_no_photo.Checked, out err))
            {
                UiHelper.ShowError(err);
                return;
            }
            UiHelper.ShowInfo(_editAd == null ? "Объявление опубликовано" : "Изменения сохранены");
            DialogResult = DialogResult.OK;
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void AdEditForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            ClearPreview();
        }
    }
}
