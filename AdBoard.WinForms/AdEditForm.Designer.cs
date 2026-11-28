namespace WindowsFormsApp
{
    partial class AdEditForm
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
            this.lbl_title = new System.Windows.Forms.Label();
            this.tb_title = new System.Windows.Forms.TextBox();
            this.lbl_cat = new System.Windows.Forms.Label();
            this.cb_category = new System.Windows.Forms.ComboBox();
            this.lbl_price = new System.Windows.Forms.Label();
            this.tb_price = new System.Windows.Forms.TextBox();
            this.lbl_city = new System.Windows.Forms.Label();
            this.tb_city = new System.Windows.Forms.TextBox();
            this.lbl_phone = new System.Windows.Forms.Label();
            this.tb_phone = new System.Windows.Forms.TextBox();
            this.lbl_desc = new System.Windows.Forms.Label();
            this.tb_description = new System.Windows.Forms.TextBox();
            this.gb_photos = new System.Windows.Forms.GroupBox();
            this.lb_photos = new System.Windows.Forms.ListBox();
            this.btn_add_photo = new System.Windows.Forms.Button();
            this.btn_remove_photo = new System.Windows.Forms.Button();
            this.pb_preview = new System.Windows.Forms.PictureBox();
            this.chk_no_photo = new System.Windows.Forms.CheckBox();
            this.btn_publish = new System.Windows.Forms.Button();
            this.btn_cancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            this.gb_photos.SuspendLayout();
            // 
            // lbl_title
            // 
            this.lbl_title.AutoSize = true;
            this.lbl_title.Location = new System.Drawing.Point(16, 14);
            this.lbl_title.Name = "lbl_title";
            this.lbl_title.TabIndex = 0;
            this.lbl_title.Text = "Название *";
            // 
            // tb_title
            // 
            this.tb_title.Location = new System.Drawing.Point(16, 36);
            this.tb_title.Name = "tb_title";
            this.tb_title.Size = new System.Drawing.Size(568, 27);
            this.tb_title.TabIndex = 1;
            // 
            // lbl_cat
            // 
            this.lbl_cat.AutoSize = true;
            this.lbl_cat.Location = new System.Drawing.Point(16, 72);
            this.lbl_cat.Name = "lbl_cat";
            this.lbl_cat.TabIndex = 2;
            this.lbl_cat.Text = "Категория *";
            // 
            // cb_category
            // 
            this.cb_category.Location = new System.Drawing.Point(16, 94);
            this.cb_category.Name = "cb_category";
            this.cb_category.Size = new System.Drawing.Size(568, 27);
            this.cb_category.TabIndex = 3;
            this.cb_category.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_category.FormattingEnabled = true;
            // 
            // lbl_price
            // 
            this.lbl_price.AutoSize = true;
            this.lbl_price.Location = new System.Drawing.Point(16, 130);
            this.lbl_price.Name = "lbl_price";
            this.lbl_price.TabIndex = 4;
            this.lbl_price.Text = "Цена, ₽ *";
            // 
            // tb_price
            // 
            this.tb_price.Location = new System.Drawing.Point(16, 152);
            this.tb_price.Name = "tb_price";
            this.tb_price.Size = new System.Drawing.Size(180, 27);
            this.tb_price.TabIndex = 5;
            // 
            // lbl_city
            // 
            this.lbl_city.AutoSize = true;
            this.lbl_city.Location = new System.Drawing.Point(210, 130);
            this.lbl_city.Name = "lbl_city";
            this.lbl_city.TabIndex = 6;
            this.lbl_city.Text = "Город *";
            // 
            // tb_city
            // 
            this.tb_city.Location = new System.Drawing.Point(210, 152);
            this.tb_city.Name = "tb_city";
            this.tb_city.Size = new System.Drawing.Size(200, 27);
            this.tb_city.TabIndex = 7;
            // 
            // lbl_phone
            // 
            this.lbl_phone.AutoSize = true;
            this.lbl_phone.Location = new System.Drawing.Point(424, 130);
            this.lbl_phone.Name = "lbl_phone";
            this.lbl_phone.TabIndex = 8;
            this.lbl_phone.Text = "Телефон (необязательно)";
            // 
            // tb_phone
            // 
            this.tb_phone.Location = new System.Drawing.Point(424, 152);
            this.tb_phone.Name = "tb_phone";
            this.tb_phone.Size = new System.Drawing.Size(160, 27);
            this.tb_phone.TabIndex = 9;
            // 
            // lbl_desc
            // 
            this.lbl_desc.AutoSize = true;
            this.lbl_desc.Location = new System.Drawing.Point(16, 188);
            this.lbl_desc.Name = "lbl_desc";
            this.lbl_desc.TabIndex = 10;
            this.lbl_desc.Text = "Описание *";
            // 
            // tb_description
            // 
            this.tb_description.Location = new System.Drawing.Point(16, 210);
            this.tb_description.Name = "tb_description";
            this.tb_description.Size = new System.Drawing.Size(568, 110);
            this.tb_description.TabIndex = 11;
            this.tb_description.Multiline = true;
            this.tb_description.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            // 
            // gb_photos
            // 
            this.gb_photos.Location = new System.Drawing.Point(16, 332);
            this.gb_photos.Name = "gb_photos";
            this.gb_photos.Size = new System.Drawing.Size(568, 230);
            this.gb_photos.TabIndex = 12;
            this.gb_photos.Text = "Фотографии (JPG/PNG, до 5 шт., до 5 МБ)";
            this.gb_photos.BackColor = System.Drawing.Color.White;
            // 
            // lb_photos
            // 
            this.lb_photos.Location = new System.Drawing.Point(12, 28);
            this.lb_photos.Name = "lb_photos";
            this.lb_photos.Size = new System.Drawing.Size(160, 120);
            this.lb_photos.TabIndex = 0;
            this.lb_photos.FormattingEnabled = true;
            // 
            // btn_add_photo
            // 
            this.btn_add_photo.Location = new System.Drawing.Point(12, 156);
            this.btn_add_photo.Name = "btn_add_photo";
            this.btn_add_photo.Size = new System.Drawing.Size(160, 30);
            this.btn_add_photo.TabIndex = 1;
            this.btn_add_photo.Text = "Добавить фото…";
            this.btn_add_photo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_add_photo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_add_photo.BackColor = System.Drawing.Color.White;
            this.btn_add_photo.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_add_photo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_add_photo.UseVisualStyleBackColor = false;
            // 
            // btn_remove_photo
            // 
            this.btn_remove_photo.Location = new System.Drawing.Point(12, 192);
            this.btn_remove_photo.Name = "btn_remove_photo";
            this.btn_remove_photo.Size = new System.Drawing.Size(160, 30);
            this.btn_remove_photo.TabIndex = 2;
            this.btn_remove_photo.Text = "Удалить фото";
            this.btn_remove_photo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_remove_photo.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_remove_photo.BackColor = System.Drawing.Color.White;
            this.btn_remove_photo.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_remove_photo.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_remove_photo.UseVisualStyleBackColor = false;
            // 
            // pb_preview
            // 
            this.pb_preview.Location = new System.Drawing.Point(184, 28);
            this.pb_preview.Name = "pb_preview";
            this.pb_preview.Size = new System.Drawing.Size(370, 150);
            this.pb_preview.TabIndex = 3;
            this.pb_preview.BackColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.pb_preview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pb_preview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            // 
            // chk_no_photo
            // 
            this.chk_no_photo.AutoSize = true;
            this.chk_no_photo.Location = new System.Drawing.Point(184, 192);
            this.chk_no_photo.Name = "chk_no_photo";
            this.chk_no_photo.Size = new System.Drawing.Size(300, 24);
            this.chk_no_photo.TabIndex = 4;
            this.chk_no_photo.Text = "Без фото";
            // 
            // btn_publish
            // 
            this.btn_publish.Location = new System.Drawing.Point(330, 580);
            this.btn_publish.Name = "btn_publish";
            this.btn_publish.Size = new System.Drawing.Size(150, 38);
            this.btn_publish.TabIndex = 13;
            this.btn_publish.Text = "Опубликовать";
            this.btn_publish.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_publish.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_publish.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_publish.ForeColor = System.Drawing.Color.White;
            this.btn_publish.FlatAppearance.BorderSize = 0;
            this.btn_publish.UseVisualStyleBackColor = false;
            // 
            // btn_cancel
            // 
            this.btn_cancel.Location = new System.Drawing.Point(490, 580);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(94, 38);
            this.btn_cancel.TabIndex = 14;
            this.btn_cancel.Text = "Отмена";
            this.btn_cancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_cancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_cancel.BackColor = System.Drawing.Color.White;
            this.btn_cancel.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_cancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_cancel.UseVisualStyleBackColor = false;
            // 
            // AdEditForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.ClientSize = new System.Drawing.Size(600, 640);
            this.Controls.Add(this.lbl_title);
            this.Controls.Add(this.tb_title);
            this.Controls.Add(this.lbl_cat);
            this.Controls.Add(this.cb_category);
            this.Controls.Add(this.lbl_price);
            this.Controls.Add(this.tb_price);
            this.Controls.Add(this.lbl_city);
            this.Controls.Add(this.tb_city);
            this.Controls.Add(this.lbl_phone);
            this.Controls.Add(this.tb_phone);
            this.Controls.Add(this.lbl_desc);
            this.Controls.Add(this.tb_description);
            this.Controls.Add(this.gb_photos);
            this.Controls.Add(this.btn_publish);
            this.Controls.Add(this.btn_cancel);
            this.CancelButton = this.btn_cancel;
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "AdEditForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Разместить объявление";
            this.gb_photos.Controls.Add(this.lb_photos);
            this.gb_photos.Controls.Add(this.btn_add_photo);
            this.gb_photos.Controls.Add(this.btn_remove_photo);
            this.gb_photos.Controls.Add(this.pb_preview);
            this.gb_photos.Controls.Add(this.chk_no_photo);
            this.gb_photos.ResumeLayout(false);
            this.gb_photos.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lbl_title;
        private System.Windows.Forms.TextBox tb_title;
        private System.Windows.Forms.Label lbl_cat;
        private System.Windows.Forms.ComboBox cb_category;
        private System.Windows.Forms.Label lbl_price;
        private System.Windows.Forms.TextBox tb_price;
        private System.Windows.Forms.Label lbl_city;
        private System.Windows.Forms.TextBox tb_city;
        private System.Windows.Forms.Label lbl_phone;
        private System.Windows.Forms.TextBox tb_phone;
        private System.Windows.Forms.Label lbl_desc;
        private System.Windows.Forms.TextBox tb_description;
        private System.Windows.Forms.GroupBox gb_photos;
        private System.Windows.Forms.ListBox lb_photos;
        private System.Windows.Forms.Button btn_add_photo;
        private System.Windows.Forms.Button btn_remove_photo;
        private System.Windows.Forms.PictureBox pb_preview;
        private System.Windows.Forms.CheckBox chk_no_photo;
        private System.Windows.Forms.Button btn_publish;
        private System.Windows.Forms.Button btn_cancel;
    }
}
