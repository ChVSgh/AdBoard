namespace WindowsFormsApp
{
    partial class AdminForm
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
            this.tc_admin = new System.Windows.Forms.TabControl();
            this.tab_complaints = new System.Windows.Forms.TabPage();
            this.dgv_complaints = new System.Windows.Forms.DataGridView();
            this.btn_c_open = new System.Windows.Forms.Button();
            this.btn_c_hide = new System.Windows.Forms.Button();
            this.btn_c_delete = new System.Windows.Forms.Button();
            this.btn_c_block = new System.Windows.Forms.Button();
            this.btn_c_reject = new System.Windows.Forms.Button();
            this.tab_ads = new System.Windows.Forms.TabPage();
            this.dgv_all = new System.Windows.Forms.DataGridView();
            this.btn_a_open = new System.Windows.Forms.Button();
            this.btn_a_block = new System.Windows.Forms.Button();
            this.btn_a_restore = new System.Windows.Forms.Button();
            this.btn_a_delete = new System.Windows.Forms.Button();
            this.tab_users = new System.Windows.Forms.TabPage();
            this.dgv_users = new System.Windows.Forms.DataGridView();
            this.btn_u_block = new System.Windows.Forms.Button();
            this.tab_categories = new System.Windows.Forms.TabPage();
            this.dgv_categories = new System.Windows.Forms.DataGridView();
            this.lbl_cat_name = new System.Windows.Forms.Label();
            this.tb_cat_name = new System.Windows.Forms.TextBox();
            this.lbl_cat_parent = new System.Windows.Forms.Label();
            this.cb_cat_parent = new System.Windows.Forms.ComboBox();
            this.btn_cat_add = new System.Windows.Forms.Button();
            this.lbl_cat_hint = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_complaints)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_all)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_users)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_categories)).BeginInit();
            this.SuspendLayout();
            this.tab_categories.SuspendLayout();
            this.tab_complaints.SuspendLayout();
            this.tab_users.SuspendLayout();
            this.tab_ads.SuspendLayout();
            this.tc_admin.SuspendLayout();
            // 
            // tc_admin
            // 
            this.tc_admin.Location = new System.Drawing.Point(12, 12);
            this.tc_admin.Name = "tc_admin";
            this.tc_admin.Size = new System.Drawing.Size(1016, 576);
            this.tc_admin.TabIndex = 0;
            // 
            // tab_complaints
            // 
            this.tab_complaints.Name = "tab_complaints";
            this.tab_complaints.TabIndex = 0;
            this.tab_complaints.Text = "Жалобы";
            this.tab_complaints.Padding = new System.Windows.Forms.Padding(3);
            this.tab_complaints.BackColor = System.Drawing.Color.White;
            // 
            // dgv_complaints
            // 
            this.dgv_complaints.Location = new System.Drawing.Point(8, 8);
            this.dgv_complaints.Name = "dgv_complaints";
            this.dgv_complaints.Size = new System.Drawing.Size(992, 430);
            this.dgv_complaints.TabIndex = 0;
            this.dgv_complaints.AllowUserToAddRows = false;
            this.dgv_complaints.AllowUserToDeleteRows = false;
            this.dgv_complaints.ReadOnly = true;
            this.dgv_complaints.RowHeadersVisible = false;
            this.dgv_complaints.MultiSelect = false;
            this.dgv_complaints.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_complaints.BackgroundColor = System.Drawing.Color.White;
            this.dgv_complaints.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // 
            // btn_c_open
            // 
            this.btn_c_open.Location = new System.Drawing.Point(8, 446);
            this.btn_c_open.Name = "btn_c_open";
            this.btn_c_open.Size = new System.Drawing.Size(170, 34);
            this.btn_c_open.TabIndex = 1;
            this.btn_c_open.Text = "Открыть объявление";
            this.btn_c_open.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_c_open.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_c_open.BackColor = System.Drawing.Color.White;
            this.btn_c_open.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_c_open.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_c_open.UseVisualStyleBackColor = false;
            // 
            // btn_c_hide
            // 
            this.btn_c_hide.Location = new System.Drawing.Point(186, 446);
            this.btn_c_hide.Name = "btn_c_hide";
            this.btn_c_hide.Size = new System.Drawing.Size(170, 34);
            this.btn_c_hide.TabIndex = 2;
            this.btn_c_hide.Text = "Скрыть объявление";
            this.btn_c_hide.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_c_hide.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_c_hide.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_c_hide.ForeColor = System.Drawing.Color.White;
            this.btn_c_hide.FlatAppearance.BorderSize = 0;
            this.btn_c_hide.UseVisualStyleBackColor = false;
            // 
            // btn_c_delete
            // 
            this.btn_c_delete.Location = new System.Drawing.Point(364, 446);
            this.btn_c_delete.Name = "btn_c_delete";
            this.btn_c_delete.Size = new System.Drawing.Size(170, 34);
            this.btn_c_delete.TabIndex = 3;
            this.btn_c_delete.Text = "Удалить объявление";
            this.btn_c_delete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_c_delete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_c_delete.BackColor = System.Drawing.Color.White;
            this.btn_c_delete.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_c_delete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_c_delete.UseVisualStyleBackColor = false;
            // 
            // btn_c_block
            // 
            this.btn_c_block.Location = new System.Drawing.Point(542, 446);
            this.btn_c_block.Name = "btn_c_block";
            this.btn_c_block.Size = new System.Drawing.Size(190, 34);
            this.btn_c_block.TabIndex = 4;
            this.btn_c_block.Text = "Заблокировать автора";
            this.btn_c_block.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_c_block.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_c_block.BackColor = System.Drawing.Color.White;
            this.btn_c_block.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_c_block.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_c_block.UseVisualStyleBackColor = false;
            // 
            // btn_c_reject
            // 
            this.btn_c_reject.Location = new System.Drawing.Point(740, 446);
            this.btn_c_reject.Name = "btn_c_reject";
            this.btn_c_reject.Size = new System.Drawing.Size(170, 34);
            this.btn_c_reject.TabIndex = 5;
            this.btn_c_reject.Text = "Отклонить жалобу";
            this.btn_c_reject.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_c_reject.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_c_reject.BackColor = System.Drawing.Color.White;
            this.btn_c_reject.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_c_reject.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_c_reject.UseVisualStyleBackColor = false;
            // 
            // tab_ads
            // 
            this.tab_ads.Name = "tab_ads";
            this.tab_ads.TabIndex = 1;
            this.tab_ads.Text = "Объявления";
            this.tab_ads.Padding = new System.Windows.Forms.Padding(3);
            this.tab_ads.BackColor = System.Drawing.Color.White;
            // 
            // dgv_all
            // 
            this.dgv_all.Location = new System.Drawing.Point(8, 8);
            this.dgv_all.Name = "dgv_all";
            this.dgv_all.Size = new System.Drawing.Size(992, 430);
            this.dgv_all.TabIndex = 0;
            this.dgv_all.AllowUserToAddRows = false;
            this.dgv_all.AllowUserToDeleteRows = false;
            this.dgv_all.ReadOnly = true;
            this.dgv_all.RowHeadersVisible = false;
            this.dgv_all.MultiSelect = false;
            this.dgv_all.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_all.BackgroundColor = System.Drawing.Color.White;
            this.dgv_all.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // 
            // btn_a_open
            // 
            this.btn_a_open.Location = new System.Drawing.Point(8, 446);
            this.btn_a_open.Name = "btn_a_open";
            this.btn_a_open.Size = new System.Drawing.Size(150, 34);
            this.btn_a_open.TabIndex = 1;
            this.btn_a_open.Text = "Открыть";
            this.btn_a_open.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_a_open.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_a_open.BackColor = System.Drawing.Color.White;
            this.btn_a_open.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_a_open.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_a_open.UseVisualStyleBackColor = false;
            // 
            // btn_a_block
            // 
            this.btn_a_block.Location = new System.Drawing.Point(166, 446);
            this.btn_a_block.Name = "btn_a_block";
            this.btn_a_block.Size = new System.Drawing.Size(150, 34);
            this.btn_a_block.TabIndex = 2;
            this.btn_a_block.Text = "Скрыть";
            this.btn_a_block.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_a_block.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_a_block.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_a_block.ForeColor = System.Drawing.Color.White;
            this.btn_a_block.FlatAppearance.BorderSize = 0;
            this.btn_a_block.UseVisualStyleBackColor = false;
            // 
            // btn_a_restore
            // 
            this.btn_a_restore.Location = new System.Drawing.Point(324, 446);
            this.btn_a_restore.Name = "btn_a_restore";
            this.btn_a_restore.Size = new System.Drawing.Size(170, 34);
            this.btn_a_restore.TabIndex = 3;
            this.btn_a_restore.Text = "Вернуть в активные";
            this.btn_a_restore.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_a_restore.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_a_restore.BackColor = System.Drawing.Color.White;
            this.btn_a_restore.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_a_restore.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_a_restore.UseVisualStyleBackColor = false;
            // 
            // btn_a_delete
            // 
            this.btn_a_delete.Location = new System.Drawing.Point(502, 446);
            this.btn_a_delete.Name = "btn_a_delete";
            this.btn_a_delete.Size = new System.Drawing.Size(120, 34);
            this.btn_a_delete.TabIndex = 4;
            this.btn_a_delete.Text = "Удалить";
            this.btn_a_delete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_a_delete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_a_delete.BackColor = System.Drawing.Color.White;
            this.btn_a_delete.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_a_delete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_a_delete.UseVisualStyleBackColor = false;
            // 
            // tab_users
            // 
            this.tab_users.Name = "tab_users";
            this.tab_users.TabIndex = 2;
            this.tab_users.Text = "Пользователи";
            this.tab_users.Padding = new System.Windows.Forms.Padding(3);
            this.tab_users.BackColor = System.Drawing.Color.White;
            // 
            // dgv_users
            // 
            this.dgv_users.Location = new System.Drawing.Point(8, 8);
            this.dgv_users.Name = "dgv_users";
            this.dgv_users.Size = new System.Drawing.Size(992, 430);
            this.dgv_users.TabIndex = 0;
            this.dgv_users.AllowUserToAddRows = false;
            this.dgv_users.AllowUserToDeleteRows = false;
            this.dgv_users.ReadOnly = true;
            this.dgv_users.RowHeadersVisible = false;
            this.dgv_users.MultiSelect = false;
            this.dgv_users.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_users.BackgroundColor = System.Drawing.Color.White;
            this.dgv_users.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // 
            // btn_u_block
            // 
            this.btn_u_block.Location = new System.Drawing.Point(8, 446);
            this.btn_u_block.Name = "btn_u_block";
            this.btn_u_block.Size = new System.Drawing.Size(280, 34);
            this.btn_u_block.TabIndex = 1;
            this.btn_u_block.Text = "Заблокировать / разблокировать";
            this.btn_u_block.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_u_block.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_u_block.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_u_block.ForeColor = System.Drawing.Color.White;
            this.btn_u_block.FlatAppearance.BorderSize = 0;
            this.btn_u_block.UseVisualStyleBackColor = false;
            // 
            // tab_categories
            // 
            this.tab_categories.Name = "tab_categories";
            this.tab_categories.TabIndex = 3;
            this.tab_categories.Text = "Категории";
            this.tab_categories.Padding = new System.Windows.Forms.Padding(3);
            this.tab_categories.BackColor = System.Drawing.Color.White;
            // 
            // dgv_categories
            // 
            this.dgv_categories.Location = new System.Drawing.Point(8, 8);
            this.dgv_categories.Name = "dgv_categories";
            this.dgv_categories.Size = new System.Drawing.Size(600, 430);
            this.dgv_categories.TabIndex = 0;
            this.dgv_categories.AllowUserToAddRows = false;
            this.dgv_categories.AllowUserToDeleteRows = false;
            this.dgv_categories.ReadOnly = true;
            this.dgv_categories.RowHeadersVisible = false;
            this.dgv_categories.MultiSelect = false;
            this.dgv_categories.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_categories.BackgroundColor = System.Drawing.Color.White;
            this.dgv_categories.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // 
            // lbl_cat_name
            // 
            this.lbl_cat_name.AutoSize = true;
            this.lbl_cat_name.Location = new System.Drawing.Point(630, 14);
            this.lbl_cat_name.Name = "lbl_cat_name";
            this.lbl_cat_name.TabIndex = 1;
            this.lbl_cat_name.Text = "Название категории";
            // 
            // tb_cat_name
            // 
            this.tb_cat_name.Location = new System.Drawing.Point(630, 36);
            this.tb_cat_name.Name = "tb_cat_name";
            this.tb_cat_name.Size = new System.Drawing.Size(340, 27);
            this.tb_cat_name.TabIndex = 2;
            // 
            // lbl_cat_parent
            // 
            this.lbl_cat_parent.AutoSize = true;
            this.lbl_cat_parent.Location = new System.Drawing.Point(630, 76);
            this.lbl_cat_parent.Name = "lbl_cat_parent";
            this.lbl_cat_parent.TabIndex = 3;
            this.lbl_cat_parent.Text = "Родительская категория";
            // 
            // cb_cat_parent
            // 
            this.cb_cat_parent.Location = new System.Drawing.Point(630, 98);
            this.cb_cat_parent.Name = "cb_cat_parent";
            this.cb_cat_parent.Size = new System.Drawing.Size(340, 27);
            this.cb_cat_parent.TabIndex = 4;
            this.cb_cat_parent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_cat_parent.FormattingEnabled = true;
            // 
            // btn_cat_add
            // 
            this.btn_cat_add.Location = new System.Drawing.Point(630, 142);
            this.btn_cat_add.Name = "btn_cat_add";
            this.btn_cat_add.Size = new System.Drawing.Size(200, 34);
            this.btn_cat_add.TabIndex = 5;
            this.btn_cat_add.Text = "Добавить категорию";
            this.btn_cat_add.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_cat_add.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_cat_add.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_cat_add.ForeColor = System.Drawing.Color.White;
            this.btn_cat_add.FlatAppearance.BorderSize = 0;
            this.btn_cat_add.UseVisualStyleBackColor = false;
            // 
            // lbl_cat_hint
            // 
            this.lbl_cat_hint.AutoSize = false;
            this.lbl_cat_hint.Location = new System.Drawing.Point(630, 192);
            this.lbl_cat_hint.Name = "lbl_cat_hint";
            this.lbl_cat_hint.Size = new System.Drawing.Size(340, 60);
            this.lbl_cat_hint.TabIndex = 6;
            this.lbl_cat_hint.Text = "Управление категориями доступно только администратору.";
            this.lbl_cat_hint.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            // 
            // AdminForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.ClientSize = new System.Drawing.Size(1040, 600);
            this.Controls.Add(this.tc_admin);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "AdminForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Модерация";
            this.tc_admin.Controls.Add(this.tab_complaints);
            this.tab_complaints.Controls.Add(this.dgv_complaints);
            this.tab_complaints.Controls.Add(this.btn_c_open);
            this.tab_complaints.Controls.Add(this.btn_c_hide);
            this.tab_complaints.Controls.Add(this.btn_c_delete);
            this.tab_complaints.Controls.Add(this.btn_c_block);
            this.tab_complaints.Controls.Add(this.btn_c_reject);
            this.tc_admin.Controls.Add(this.tab_ads);
            this.tab_ads.Controls.Add(this.dgv_all);
            this.tab_ads.Controls.Add(this.btn_a_open);
            this.tab_ads.Controls.Add(this.btn_a_block);
            this.tab_ads.Controls.Add(this.btn_a_restore);
            this.tab_ads.Controls.Add(this.btn_a_delete);
            this.tc_admin.Controls.Add(this.tab_users);
            this.tab_users.Controls.Add(this.dgv_users);
            this.tab_users.Controls.Add(this.btn_u_block);
            this.tc_admin.Controls.Add(this.tab_categories);
            this.tab_categories.Controls.Add(this.dgv_categories);
            this.tab_categories.Controls.Add(this.lbl_cat_name);
            this.tab_categories.Controls.Add(this.tb_cat_name);
            this.tab_categories.Controls.Add(this.lbl_cat_parent);
            this.tab_categories.Controls.Add(this.cb_cat_parent);
            this.tab_categories.Controls.Add(this.btn_cat_add);
            this.tab_categories.Controls.Add(this.lbl_cat_hint);
            this.tab_categories.ResumeLayout(false);
            this.tab_categories.PerformLayout();
            this.tab_complaints.ResumeLayout(false);
            this.tab_complaints.PerformLayout();
            this.tab_users.ResumeLayout(false);
            this.tab_users.PerformLayout();
            this.tab_ads.ResumeLayout(false);
            this.tab_ads.PerformLayout();
            this.tc_admin.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_complaints)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_all)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_users)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_categories)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TabControl tc_admin;
        private System.Windows.Forms.TabPage tab_complaints;
        private System.Windows.Forms.DataGridView dgv_complaints;
        private System.Windows.Forms.Button btn_c_open;
        private System.Windows.Forms.Button btn_c_hide;
        private System.Windows.Forms.Button btn_c_delete;
        private System.Windows.Forms.Button btn_c_block;
        private System.Windows.Forms.Button btn_c_reject;
        private System.Windows.Forms.TabPage tab_ads;
        private System.Windows.Forms.DataGridView dgv_all;
        private System.Windows.Forms.Button btn_a_open;
        private System.Windows.Forms.Button btn_a_block;
        private System.Windows.Forms.Button btn_a_restore;
        private System.Windows.Forms.Button btn_a_delete;
        private System.Windows.Forms.TabPage tab_users;
        private System.Windows.Forms.DataGridView dgv_users;
        private System.Windows.Forms.Button btn_u_block;
        private System.Windows.Forms.TabPage tab_categories;
        private System.Windows.Forms.DataGridView dgv_categories;
        private System.Windows.Forms.Label lbl_cat_name;
        private System.Windows.Forms.TextBox tb_cat_name;
        private System.Windows.Forms.Label lbl_cat_parent;
        private System.Windows.Forms.ComboBox cb_cat_parent;
        private System.Windows.Forms.Button btn_cat_add;
        private System.Windows.Forms.Label lbl_cat_hint;
    }
}
