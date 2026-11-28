namespace WindowsFormsApp
{
    partial class AdForm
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
            this.pb_photo = new System.Windows.Forms.PictureBox();
            this.btn_prev = new System.Windows.Forms.Button();
            this.lbl_photo_info = new System.Windows.Forms.Label();
            this.btn_next = new System.Windows.Forms.Button();
            this.lbl_title = new System.Windows.Forms.Label();
            this.lbl_price = new System.Windows.Forms.Label();
            this.lbl_info = new System.Windows.Forms.Label();
            this.btn_write = new System.Windows.Forms.Button();
            this.btn_favorite = new System.Windows.Forms.Button();
            this.btn_complain = new System.Windows.Forms.Button();
            this.btn_edit = new System.Windows.Forms.Button();
            this.btn_sold = new System.Windows.Forms.Button();
            this.btn_delete = new System.Windows.Forms.Button();
            this.btn_block = new System.Windows.Forms.Button();
            this.lbl_desc_title = new System.Windows.Forms.Label();
            this.tb_description = new System.Windows.Forms.TextBox();
            this.lbl_hist_title = new System.Windows.Forms.Label();
            this.tb_history = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // pb_photo
            // 
            this.pb_photo.Location = new System.Drawing.Point(16, 16);
            this.pb_photo.Name = "pb_photo";
            this.pb_photo.Size = new System.Drawing.Size(360, 270);
            this.pb_photo.TabIndex = 0;
            this.pb_photo.BackColor = System.Drawing.Color.White;
            this.pb_photo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pb_photo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            // 
            // btn_prev
            // 
            this.btn_prev.Location = new System.Drawing.Point(16, 292);
            this.btn_prev.Name = "btn_prev";
            this.btn_prev.Size = new System.Drawing.Size(40, 28);
            this.btn_prev.TabIndex = 1;
            this.btn_prev.Text = "◀";
            this.btn_prev.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_prev.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_prev.BackColor = System.Drawing.Color.White;
            this.btn_prev.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_prev.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_prev.UseVisualStyleBackColor = false;
            // 
            // lbl_photo_info
            // 
            this.lbl_photo_info.AutoSize = false;
            this.lbl_photo_info.Location = new System.Drawing.Point(62, 296);
            this.lbl_photo_info.Name = "lbl_photo_info";
            this.lbl_photo_info.Size = new System.Drawing.Size(260, 20);
            this.lbl_photo_info.TabIndex = 2;
            this.lbl_photo_info.Text = "Нет фото";
            this.lbl_photo_info.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            this.lbl_photo_info.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_next
            // 
            this.btn_next.Location = new System.Drawing.Point(336, 292);
            this.btn_next.Name = "btn_next";
            this.btn_next.Size = new System.Drawing.Size(40, 28);
            this.btn_next.TabIndex = 3;
            this.btn_next.Text = "▶";
            this.btn_next.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_next.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_next.BackColor = System.Drawing.Color.White;
            this.btn_next.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_next.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_next.UseVisualStyleBackColor = false;
            // 
            // lbl_title
            // 
            this.lbl_title.AutoSize = false;
            this.lbl_title.Location = new System.Drawing.Point(392, 16);
            this.lbl_title.Name = "lbl_title";
            this.lbl_title.Size = new System.Drawing.Size(452, 60);
            this.lbl_title.TabIndex = 4;
            this.lbl_title.Text = "";
            this.lbl_title.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            // 
            // lbl_price
            // 
            this.lbl_price.AutoSize = false;
            this.lbl_price.Location = new System.Drawing.Point(392, 80);
            this.lbl_price.Name = "lbl_price";
            this.lbl_price.Size = new System.Drawing.Size(452, 34);
            this.lbl_price.TabIndex = 5;
            this.lbl_price.Text = "";
            this.lbl_price.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lbl_price.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            // 
            // lbl_info
            // 
            this.lbl_info.AutoSize = false;
            this.lbl_info.Location = new System.Drawing.Point(392, 120);
            this.lbl_info.Name = "lbl_info";
            this.lbl_info.Size = new System.Drawing.Size(452, 150);
            this.lbl_info.TabIndex = 6;
            this.lbl_info.Text = "";
            // 
            // btn_write
            // 
            this.btn_write.Location = new System.Drawing.Point(392, 284);
            this.btn_write.Name = "btn_write";
            this.btn_write.Size = new System.Drawing.Size(200, 36);
            this.btn_write.TabIndex = 7;
            this.btn_write.Text = "Написать автору";
            this.btn_write.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_write.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_write.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_write.ForeColor = System.Drawing.Color.White;
            this.btn_write.FlatAppearance.BorderSize = 0;
            this.btn_write.UseVisualStyleBackColor = false;
            // 
            // btn_favorite
            // 
            this.btn_favorite.Location = new System.Drawing.Point(600, 284);
            this.btn_favorite.Name = "btn_favorite";
            this.btn_favorite.Size = new System.Drawing.Size(130, 36);
            this.btn_favorite.TabIndex = 8;
            this.btn_favorite.Text = "В избранное";
            this.btn_favorite.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_favorite.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_favorite.BackColor = System.Drawing.Color.White;
            this.btn_favorite.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_favorite.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_favorite.UseVisualStyleBackColor = false;
            // 
            // btn_complain
            // 
            this.btn_complain.Location = new System.Drawing.Point(738, 284);
            this.btn_complain.Name = "btn_complain";
            this.btn_complain.Size = new System.Drawing.Size(106, 36);
            this.btn_complain.TabIndex = 9;
            this.btn_complain.Text = "Пожаловаться";
            this.btn_complain.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_complain.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_complain.BackColor = System.Drawing.Color.White;
            this.btn_complain.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_complain.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_complain.UseVisualStyleBackColor = false;
            // 
            // btn_edit
            // 
            this.btn_edit.Location = new System.Drawing.Point(392, 328);
            this.btn_edit.Name = "btn_edit";
            this.btn_edit.Size = new System.Drawing.Size(130, 32);
            this.btn_edit.TabIndex = 10;
            this.btn_edit.Text = "Редактировать";
            this.btn_edit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_edit.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_edit.BackColor = System.Drawing.Color.White;
            this.btn_edit.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_edit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_edit.UseVisualStyleBackColor = false;
            // 
            // btn_sold
            // 
            this.btn_sold.Location = new System.Drawing.Point(530, 328);
            this.btn_sold.Name = "btn_sold";
            this.btn_sold.Size = new System.Drawing.Size(190, 32);
            this.btn_sold.TabIndex = 11;
            this.btn_sold.Text = "Отметить как проданное";
            this.btn_sold.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_sold.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_sold.BackColor = System.Drawing.Color.White;
            this.btn_sold.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_sold.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_sold.UseVisualStyleBackColor = false;
            // 
            // btn_delete
            // 
            this.btn_delete.Location = new System.Drawing.Point(728, 328);
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Size = new System.Drawing.Size(116, 32);
            this.btn_delete.TabIndex = 12;
            this.btn_delete.Text = "Удалить";
            this.btn_delete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_delete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_delete.BackColor = System.Drawing.Color.White;
            this.btn_delete.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_delete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_delete.UseVisualStyleBackColor = false;
            // 
            // btn_block
            // 
            this.btn_block.Location = new System.Drawing.Point(392, 328);
            this.btn_block.Name = "btn_block";
            this.btn_block.Size = new System.Drawing.Size(200, 32);
            this.btn_block.TabIndex = 13;
            this.btn_block.Text = "Скрыть объявление";
            this.btn_block.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_block.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_block.BackColor = System.Drawing.Color.White;
            this.btn_block.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_block.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_block.UseVisualStyleBackColor = false;
            // 
            // lbl_desc_title
            // 
            this.lbl_desc_title.AutoSize = true;
            this.lbl_desc_title.Location = new System.Drawing.Point(16, 332);
            this.lbl_desc_title.Name = "lbl_desc_title";
            this.lbl_desc_title.TabIndex = 14;
            this.lbl_desc_title.Text = "Описание";
            this.lbl_desc_title.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            // 
            // tb_description
            // 
            this.tb_description.Location = new System.Drawing.Point(16, 356);
            this.tb_description.Name = "tb_description";
            this.tb_description.Size = new System.Drawing.Size(360, 120);
            this.tb_description.TabIndex = 15;
            this.tb_description.BackColor = System.Drawing.Color.White;
            this.tb_description.Multiline = true;
            this.tb_description.ReadOnly = true;
            this.tb_description.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            // 
            // lbl_hist_title
            // 
            this.lbl_hist_title.AutoSize = true;
            this.lbl_hist_title.Location = new System.Drawing.Point(16, 492);
            this.lbl_hist_title.Name = "lbl_hist_title";
            this.lbl_hist_title.TabIndex = 16;
            this.lbl_hist_title.Text = "История статусов";
            this.lbl_hist_title.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            // 
            // tb_history
            // 
            this.tb_history.Location = new System.Drawing.Point(16, 516);
            this.tb_history.Name = "tb_history";
            this.tb_history.Size = new System.Drawing.Size(828, 108);
            this.tb_history.TabIndex = 17;
            this.tb_history.BackColor = System.Drawing.Color.White;
            this.tb_history.Multiline = true;
            this.tb_history.ReadOnly = true;
            this.tb_history.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            // 
            // AdForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.ClientSize = new System.Drawing.Size(860, 640);
            this.Controls.Add(this.pb_photo);
            this.Controls.Add(this.btn_prev);
            this.Controls.Add(this.lbl_photo_info);
            this.Controls.Add(this.btn_next);
            this.Controls.Add(this.lbl_title);
            this.Controls.Add(this.lbl_price);
            this.Controls.Add(this.lbl_info);
            this.Controls.Add(this.btn_write);
            this.Controls.Add(this.btn_favorite);
            this.Controls.Add(this.btn_complain);
            this.Controls.Add(this.btn_edit);
            this.Controls.Add(this.btn_sold);
            this.Controls.Add(this.btn_delete);
            this.Controls.Add(this.btn_block);
            this.Controls.Add(this.lbl_desc_title);
            this.Controls.Add(this.tb_description);
            this.Controls.Add(this.lbl_hist_title);
            this.Controls.Add(this.tb_history);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "AdForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Объявление";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.PictureBox pb_photo;
        private System.Windows.Forms.Button btn_prev;
        private System.Windows.Forms.Label lbl_photo_info;
        private System.Windows.Forms.Button btn_next;
        private System.Windows.Forms.Label lbl_title;
        private System.Windows.Forms.Label lbl_price;
        private System.Windows.Forms.Label lbl_info;
        private System.Windows.Forms.Button btn_write;
        private System.Windows.Forms.Button btn_favorite;
        private System.Windows.Forms.Button btn_complain;
        private System.Windows.Forms.Button btn_edit;
        private System.Windows.Forms.Button btn_sold;
        private System.Windows.Forms.Button btn_delete;
        private System.Windows.Forms.Button btn_block;
        private System.Windows.Forms.Label lbl_desc_title;
        private System.Windows.Forms.TextBox tb_description;
        private System.Windows.Forms.Label lbl_hist_title;
        private System.Windows.Forms.TextBox tb_history;
    }
}
