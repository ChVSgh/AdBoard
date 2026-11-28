namespace WindowsFormsApp
{
    partial class MainForm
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
            this.pnl_top = new System.Windows.Forms.Panel();
            this.lbl_logo = new System.Windows.Forms.Label();
            this.tb_search = new System.Windows.Forms.TextBox();
            this.btn_search = new System.Windows.Forms.Button();
            this.lbl_user = new System.Windows.Forms.Label();
            this.btn_login = new System.Windows.Forms.Button();
            this.btn_add = new System.Windows.Forms.Button();
            this.btn_cabinet = new System.Windows.Forms.Button();
            this.btn_messages = new System.Windows.Forms.Button();
            this.btn_notify = new System.Windows.Forms.Button();
            this.btn_admin = new System.Windows.Forms.Button();
            this.gb_filters = new System.Windows.Forms.GroupBox();
            this.lbl_f_category = new System.Windows.Forms.Label();
            this.cb_category = new System.Windows.Forms.ComboBox();
            this.lbl_f_from = new System.Windows.Forms.Label();
            this.lbl_f_to = new System.Windows.Forms.Label();
            this.tb_price_from = new System.Windows.Forms.TextBox();
            this.tb_price_to = new System.Windows.Forms.TextBox();
            this.lbl_f_city = new System.Windows.Forms.Label();
            this.tb_city = new System.Windows.Forms.TextBox();
            this.lbl_f_period = new System.Windows.Forms.Label();
            this.cb_period = new System.Windows.Forms.ComboBox();
            this.lbl_f_sort = new System.Windows.Forms.Label();
            this.cb_sort = new System.Windows.Forms.ComboBox();
            this.btn_apply = new System.Windows.Forms.Button();
            this.btn_reset = new System.Windows.Forms.Button();
            this.dgv_ads = new System.Windows.Forms.DataGridView();
            this.lbl_count = new System.Windows.Forms.Label();
            this.btn_open = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_ads)).BeginInit();
            this.SuspendLayout();
            this.pnl_top.SuspendLayout();
            this.gb_filters.SuspendLayout();
            // 
            // pnl_top
            // 
            this.pnl_top.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnl_top.Location = new System.Drawing.Point(0, 0);
            this.pnl_top.Name = "pnl_top";
            this.pnl_top.Size = new System.Drawing.Size(1100, 100);
            this.pnl_top.TabIndex = 0;
            this.pnl_top.BackColor = System.Drawing.Color.White;
            // 
            // lbl_logo
            // 
            this.lbl_logo.AutoSize = true;
            this.lbl_logo.Location = new System.Drawing.Point(16, 12);
            this.lbl_logo.Name = "lbl_logo";
            this.lbl_logo.TabIndex = 0;
            this.lbl_logo.Text = "Объявления24";
            this.lbl_logo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.lbl_logo.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            // 
            // tb_search
            // 
            this.tb_search.Location = new System.Drawing.Point(230, 18);
            this.tb_search.Name = "tb_search";
            this.tb_search.Size = new System.Drawing.Size(500, 27);
            this.tb_search.TabIndex = 1;
            // 
            // btn_search
            // 
            this.btn_search.Location = new System.Drawing.Point(740, 15);
            this.btn_search.Name = "btn_search";
            this.btn_search.Size = new System.Drawing.Size(90, 32);
            this.btn_search.TabIndex = 2;
            this.btn_search.Text = "Найти";
            this.btn_search.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_search.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_search.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_search.ForeColor = System.Drawing.Color.White;
            this.btn_search.FlatAppearance.BorderSize = 0;
            this.btn_search.UseVisualStyleBackColor = false;
            // 
            // lbl_user
            // 
            this.lbl_user.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_user.AutoSize = false;
            this.lbl_user.Location = new System.Drawing.Point(850, 12);
            this.lbl_user.Name = "lbl_user";
            this.lbl_user.Size = new System.Drawing.Size(230, 20);
            this.lbl_user.TabIndex = 3;
            this.lbl_user.Text = "Вы не вошли (гость)";
            this.lbl_user.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            // 
            // btn_login
            // 
            this.btn_login.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_login.Location = new System.Drawing.Point(850, 38);
            this.btn_login.Name = "btn_login";
            this.btn_login.Size = new System.Drawing.Size(110, 30);
            this.btn_login.TabIndex = 4;
            this.btn_login.Text = "Войти";
            this.btn_login.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_login.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_login.BackColor = System.Drawing.Color.White;
            this.btn_login.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_login.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_login.UseVisualStyleBackColor = false;
            // 
            // btn_add
            // 
            this.btn_add.Location = new System.Drawing.Point(16, 58);
            this.btn_add.Name = "btn_add";
            this.btn_add.Size = new System.Drawing.Size(210, 32);
            this.btn_add.TabIndex = 5;
            this.btn_add.Text = "+ Разместить объявление";
            this.btn_add.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_add.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_add.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_add.ForeColor = System.Drawing.Color.White;
            this.btn_add.FlatAppearance.BorderSize = 0;
            this.btn_add.UseVisualStyleBackColor = false;
            // 
            // btn_cabinet
            // 
            this.btn_cabinet.Location = new System.Drawing.Point(236, 58);
            this.btn_cabinet.Name = "btn_cabinet";
            this.btn_cabinet.Size = new System.Drawing.Size(110, 32);
            this.btn_cabinet.TabIndex = 6;
            this.btn_cabinet.Text = "Кабинет";
            this.btn_cabinet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_cabinet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_cabinet.BackColor = System.Drawing.Color.White;
            this.btn_cabinet.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_cabinet.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_cabinet.UseVisualStyleBackColor = false;
            // 
            // btn_messages
            // 
            this.btn_messages.Location = new System.Drawing.Point(356, 58);
            this.btn_messages.Name = "btn_messages";
            this.btn_messages.Size = new System.Drawing.Size(110, 32);
            this.btn_messages.TabIndex = 7;
            this.btn_messages.Text = "Сообщения";
            this.btn_messages.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_messages.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_messages.BackColor = System.Drawing.Color.White;
            this.btn_messages.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_messages.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_messages.UseVisualStyleBackColor = false;
            // 
            // btn_notify
            // 
            this.btn_notify.Location = new System.Drawing.Point(476, 58);
            this.btn_notify.Name = "btn_notify";
            this.btn_notify.Size = new System.Drawing.Size(160, 32);
            this.btn_notify.TabIndex = 8;
            this.btn_notify.Text = "Уведомления (0)";
            this.btn_notify.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_notify.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_notify.BackColor = System.Drawing.Color.White;
            this.btn_notify.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_notify.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_notify.UseVisualStyleBackColor = false;
            // 
            // btn_admin
            // 
            this.btn_admin.Location = new System.Drawing.Point(646, 58);
            this.btn_admin.Name = "btn_admin";
            this.btn_admin.Size = new System.Drawing.Size(110, 32);
            this.btn_admin.TabIndex = 9;
            this.btn_admin.Text = "Модерация";
            this.btn_admin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_admin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_admin.BackColor = System.Drawing.Color.White;
            this.btn_admin.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_admin.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_admin.UseVisualStyleBackColor = false;
            this.btn_admin.Visible = false;
            // 
            // gb_filters
            // 
            this.gb_filters.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left)));
            this.gb_filters.Location = new System.Drawing.Point(12, 112);
            this.gb_filters.Name = "gb_filters";
            this.gb_filters.Size = new System.Drawing.Size(240, 556);
            this.gb_filters.TabIndex = 1;
            this.gb_filters.Text = "Фильтры";
            this.gb_filters.BackColor = System.Drawing.Color.White;
            // 
            // lbl_f_category
            // 
            this.lbl_f_category.AutoSize = true;
            this.lbl_f_category.Location = new System.Drawing.Point(12, 28);
            this.lbl_f_category.Name = "lbl_f_category";
            this.lbl_f_category.TabIndex = 0;
            this.lbl_f_category.Text = "Категория";
            // 
            // cb_category
            // 
            this.cb_category.Location = new System.Drawing.Point(12, 50);
            this.cb_category.Name = "cb_category";
            this.cb_category.Size = new System.Drawing.Size(214, 27);
            this.cb_category.TabIndex = 1;
            this.cb_category.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_category.FormattingEnabled = true;
            // 
            // lbl_f_from
            // 
            this.lbl_f_from.AutoSize = true;
            this.lbl_f_from.Location = new System.Drawing.Point(12, 90);
            this.lbl_f_from.Name = "lbl_f_from";
            this.lbl_f_from.TabIndex = 2;
            this.lbl_f_from.Text = "Цена от";
            // 
            // lbl_f_to
            // 
            this.lbl_f_to.AutoSize = true;
            this.lbl_f_to.Location = new System.Drawing.Point(126, 90);
            this.lbl_f_to.Name = "lbl_f_to";
            this.lbl_f_to.TabIndex = 3;
            this.lbl_f_to.Text = "до";
            // 
            // tb_price_from
            // 
            this.tb_price_from.Location = new System.Drawing.Point(12, 112);
            this.tb_price_from.Name = "tb_price_from";
            this.tb_price_from.Size = new System.Drawing.Size(100, 27);
            this.tb_price_from.TabIndex = 4;
            // 
            // tb_price_to
            // 
            this.tb_price_to.Location = new System.Drawing.Point(126, 112);
            this.tb_price_to.Name = "tb_price_to";
            this.tb_price_to.Size = new System.Drawing.Size(100, 27);
            this.tb_price_to.TabIndex = 5;
            // 
            // lbl_f_city
            // 
            this.lbl_f_city.AutoSize = true;
            this.lbl_f_city.Location = new System.Drawing.Point(12, 152);
            this.lbl_f_city.Name = "lbl_f_city";
            this.lbl_f_city.TabIndex = 6;
            this.lbl_f_city.Text = "Город";
            // 
            // tb_city
            // 
            this.tb_city.Location = new System.Drawing.Point(12, 174);
            this.tb_city.Name = "tb_city";
            this.tb_city.Size = new System.Drawing.Size(214, 27);
            this.tb_city.TabIndex = 7;
            // 
            // lbl_f_period
            // 
            this.lbl_f_period.AutoSize = true;
            this.lbl_f_period.Location = new System.Drawing.Point(12, 214);
            this.lbl_f_period.Name = "lbl_f_period";
            this.lbl_f_period.TabIndex = 8;
            this.lbl_f_period.Text = "Дата публикации";
            // 
            // cb_period
            // 
            this.cb_period.Location = new System.Drawing.Point(12, 236);
            this.cb_period.Name = "cb_period";
            this.cb_period.Size = new System.Drawing.Size(214, 27);
            this.cb_period.TabIndex = 9;
            this.cb_period.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_period.FormattingEnabled = true;
            // 
            // lbl_f_sort
            // 
            this.lbl_f_sort.AutoSize = true;
            this.lbl_f_sort.Location = new System.Drawing.Point(12, 276);
            this.lbl_f_sort.Name = "lbl_f_sort";
            this.lbl_f_sort.TabIndex = 10;
            this.lbl_f_sort.Text = "Сортировка";
            // 
            // cb_sort
            // 
            this.cb_sort.Location = new System.Drawing.Point(12, 298);
            this.cb_sort.Name = "cb_sort";
            this.cb_sort.Size = new System.Drawing.Size(214, 27);
            this.cb_sort.TabIndex = 11;
            this.cb_sort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_sort.FormattingEnabled = true;
            // 
            // btn_apply
            // 
            this.btn_apply.Location = new System.Drawing.Point(12, 348);
            this.btn_apply.Name = "btn_apply";
            this.btn_apply.Size = new System.Drawing.Size(214, 34);
            this.btn_apply.TabIndex = 12;
            this.btn_apply.Text = "Применить фильтры";
            this.btn_apply.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_apply.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_apply.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_apply.ForeColor = System.Drawing.Color.White;
            this.btn_apply.FlatAppearance.BorderSize = 0;
            this.btn_apply.UseVisualStyleBackColor = false;
            // 
            // btn_reset
            // 
            this.btn_reset.Location = new System.Drawing.Point(12, 390);
            this.btn_reset.Name = "btn_reset";
            this.btn_reset.Size = new System.Drawing.Size(214, 34);
            this.btn_reset.TabIndex = 13;
            this.btn_reset.Text = "Сбросить";
            this.btn_reset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_reset.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_reset.BackColor = System.Drawing.Color.White;
            this.btn_reset.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_reset.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_reset.UseVisualStyleBackColor = false;
            // 
            // dgv_ads
            // 
            this.dgv_ads.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv_ads.Location = new System.Drawing.Point(264, 112);
            this.dgv_ads.Name = "dgv_ads";
            this.dgv_ads.Size = new System.Drawing.Size(824, 490);
            this.dgv_ads.TabIndex = 2;
            this.dgv_ads.AllowUserToAddRows = false;
            this.dgv_ads.AllowUserToDeleteRows = false;
            this.dgv_ads.ReadOnly = true;
            this.dgv_ads.RowHeadersVisible = false;
            this.dgv_ads.MultiSelect = false;
            this.dgv_ads.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_ads.BackgroundColor = System.Drawing.Color.White;
            this.dgv_ads.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // 
            // lbl_count
            // 
            this.lbl_count.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lbl_count.AutoSize = false;
            this.lbl_count.Location = new System.Drawing.Point(264, 614);
            this.lbl_count.Name = "lbl_count";
            this.lbl_count.Size = new System.Drawing.Size(500, 22);
            this.lbl_count.TabIndex = 3;
            this.lbl_count.Text = "";
            // 
            // btn_open
            // 
            this.btn_open.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btn_open.Location = new System.Drawing.Point(888, 608);
            this.btn_open.Name = "btn_open";
            this.btn_open.Size = new System.Drawing.Size(200, 34);
            this.btn_open.TabIndex = 4;
            this.btn_open.Text = "Открыть объявление";
            this.btn_open.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_open.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_open.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_open.ForeColor = System.Drawing.Color.White;
            this.btn_open.FlatAppearance.BorderSize = 0;
            this.btn_open.UseVisualStyleBackColor = false;
            // 
            // MainForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.ClientSize = new System.Drawing.Size(1100, 680);
            this.Controls.Add(this.pnl_top);
            this.Controls.Add(this.gb_filters);
            this.Controls.Add(this.dgv_ads);
            this.Controls.Add(this.lbl_count);
            this.Controls.Add(this.btn_open);
            this.AcceptButton = this.btn_search;
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Объявления24 — Доска объявлений";
            this.pnl_top.Controls.Add(this.lbl_logo);
            this.pnl_top.Controls.Add(this.tb_search);
            this.pnl_top.Controls.Add(this.btn_search);
            this.pnl_top.Controls.Add(this.lbl_user);
            this.pnl_top.Controls.Add(this.btn_login);
            this.pnl_top.Controls.Add(this.btn_add);
            this.pnl_top.Controls.Add(this.btn_cabinet);
            this.pnl_top.Controls.Add(this.btn_messages);
            this.pnl_top.Controls.Add(this.btn_notify);
            this.pnl_top.Controls.Add(this.btn_admin);
            this.gb_filters.Controls.Add(this.lbl_f_category);
            this.gb_filters.Controls.Add(this.cb_category);
            this.gb_filters.Controls.Add(this.lbl_f_from);
            this.gb_filters.Controls.Add(this.lbl_f_to);
            this.gb_filters.Controls.Add(this.tb_price_from);
            this.gb_filters.Controls.Add(this.tb_price_to);
            this.gb_filters.Controls.Add(this.lbl_f_city);
            this.gb_filters.Controls.Add(this.tb_city);
            this.gb_filters.Controls.Add(this.lbl_f_period);
            this.gb_filters.Controls.Add(this.cb_period);
            this.gb_filters.Controls.Add(this.lbl_f_sort);
            this.gb_filters.Controls.Add(this.cb_sort);
            this.gb_filters.Controls.Add(this.btn_apply);
            this.gb_filters.Controls.Add(this.btn_reset);
            this.pnl_top.ResumeLayout(false);
            this.pnl_top.PerformLayout();
            this.gb_filters.ResumeLayout(false);
            this.gb_filters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_ads)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnl_top;
        private System.Windows.Forms.Label lbl_logo;
        private System.Windows.Forms.TextBox tb_search;
        private System.Windows.Forms.Button btn_search;
        private System.Windows.Forms.Label lbl_user;
        private System.Windows.Forms.Button btn_login;
        private System.Windows.Forms.Button btn_add;
        private System.Windows.Forms.Button btn_cabinet;
        private System.Windows.Forms.Button btn_messages;
        private System.Windows.Forms.Button btn_notify;
        private System.Windows.Forms.Button btn_admin;
        private System.Windows.Forms.GroupBox gb_filters;
        private System.Windows.Forms.Label lbl_f_category;
        private System.Windows.Forms.ComboBox cb_category;
        private System.Windows.Forms.Label lbl_f_from;
        private System.Windows.Forms.Label lbl_f_to;
        private System.Windows.Forms.TextBox tb_price_from;
        private System.Windows.Forms.TextBox tb_price_to;
        private System.Windows.Forms.Label lbl_f_city;
        private System.Windows.Forms.TextBox tb_city;
        private System.Windows.Forms.Label lbl_f_period;
        private System.Windows.Forms.ComboBox cb_period;
        private System.Windows.Forms.Label lbl_f_sort;
        private System.Windows.Forms.ComboBox cb_sort;
        private System.Windows.Forms.Button btn_apply;
        private System.Windows.Forms.Button btn_reset;
        private System.Windows.Forms.DataGridView dgv_ads;
        private System.Windows.Forms.Label lbl_count;
        private System.Windows.Forms.Button btn_open;
    }
}
