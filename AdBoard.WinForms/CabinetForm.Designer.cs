namespace WindowsFormsApp
{
    partial class CabinetForm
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
            this.lbl_user = new System.Windows.Forms.Label();
            this.lbl_stats = new System.Windows.Forms.Label();
            this.tc_cab = new System.Windows.Forms.TabControl();
            this.tab_my = new System.Windows.Forms.TabPage();
            this.dgv_my = new System.Windows.Forms.DataGridView();
            this.btn_new = new System.Windows.Forms.Button();
            this.btn_open = new System.Windows.Forms.Button();
            this.btn_edit = new System.Windows.Forms.Button();
            this.btn_sold = new System.Windows.Forms.Button();
            this.btn_activate = new System.Windows.Forms.Button();
            this.btn_delete = new System.Windows.Forms.Button();
            this.tab_fav = new System.Windows.Forms.TabPage();
            this.dgv_fav = new System.Windows.Forms.DataGridView();
            this.btn_fav_open = new System.Windows.Forms.Button();
            this.btn_fav_remove = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_my)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_fav)).BeginInit();
            this.SuspendLayout();
            this.tc_cab.SuspendLayout();
            this.tab_my.SuspendLayout();
            this.tab_fav.SuspendLayout();
            // 
            // lbl_user
            // 
            this.lbl_user.AutoSize = false;
            this.lbl_user.Location = new System.Drawing.Point(16, 10);
            this.lbl_user.Name = "lbl_user";
            this.lbl_user.Size = new System.Drawing.Size(900, 26);
            this.lbl_user.TabIndex = 0;
            this.lbl_user.Text = "";
            this.lbl_user.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            // 
            // lbl_stats
            // 
            this.lbl_stats.AutoSize = false;
            this.lbl_stats.Location = new System.Drawing.Point(16, 40);
            this.lbl_stats.Name = "lbl_stats";
            this.lbl_stats.Size = new System.Drawing.Size(900, 22);
            this.lbl_stats.TabIndex = 1;
            this.lbl_stats.Text = "";
            this.lbl_stats.ForeColor = System.Drawing.Color.FromArgb(107, 114, 128);
            // 
            // tc_cab
            // 
            this.tc_cab.Location = new System.Drawing.Point(16, 72);
            this.tc_cab.Name = "tc_cab";
            this.tc_cab.Size = new System.Drawing.Size(908, 490);
            this.tc_cab.TabIndex = 2;
            // 
            // tab_my
            // 
            this.tab_my.Name = "tab_my";
            this.tab_my.TabIndex = 0;
            this.tab_my.Text = "Мои объявления";
            this.tab_my.Padding = new System.Windows.Forms.Padding(3);
            this.tab_my.BackColor = System.Drawing.Color.White;
            // 
            // dgv_my
            // 
            this.dgv_my.Location = new System.Drawing.Point(8, 8);
            this.dgv_my.Name = "dgv_my";
            this.dgv_my.Size = new System.Drawing.Size(884, 360);
            this.dgv_my.TabIndex = 0;
            this.dgv_my.AllowUserToAddRows = false;
            this.dgv_my.AllowUserToDeleteRows = false;
            this.dgv_my.ReadOnly = true;
            this.dgv_my.RowHeadersVisible = false;
            this.dgv_my.MultiSelect = false;
            this.dgv_my.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_my.BackgroundColor = System.Drawing.Color.White;
            this.dgv_my.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // 
            // btn_new
            // 
            this.btn_new.Location = new System.Drawing.Point(8, 380);
            this.btn_new.Name = "btn_new";
            this.btn_new.Size = new System.Drawing.Size(150, 34);
            this.btn_new.TabIndex = 1;
            this.btn_new.Text = "Новое объявление";
            this.btn_new.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_new.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_new.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_new.ForeColor = System.Drawing.Color.White;
            this.btn_new.FlatAppearance.BorderSize = 0;
            this.btn_new.UseVisualStyleBackColor = false;
            // 
            // btn_open
            // 
            this.btn_open.Location = new System.Drawing.Point(166, 380);
            this.btn_open.Name = "btn_open";
            this.btn_open.Size = new System.Drawing.Size(110, 34);
            this.btn_open.TabIndex = 2;
            this.btn_open.Text = "Открыть";
            this.btn_open.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_open.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_open.BackColor = System.Drawing.Color.White;
            this.btn_open.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_open.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_open.UseVisualStyleBackColor = false;
            // 
            // btn_edit
            // 
            this.btn_edit.Location = new System.Drawing.Point(284, 380);
            this.btn_edit.Name = "btn_edit";
            this.btn_edit.Size = new System.Drawing.Size(130, 34);
            this.btn_edit.TabIndex = 3;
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
            this.btn_sold.Location = new System.Drawing.Point(422, 380);
            this.btn_sold.Name = "btn_sold";
            this.btn_sold.Size = new System.Drawing.Size(190, 34);
            this.btn_sold.TabIndex = 4;
            this.btn_sold.Text = "Отметить как проданное";
            this.btn_sold.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_sold.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_sold.BackColor = System.Drawing.Color.White;
            this.btn_sold.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_sold.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_sold.UseVisualStyleBackColor = false;
            // 
            // btn_activate
            // 
            this.btn_activate.Location = new System.Drawing.Point(620, 380);
            this.btn_activate.Name = "btn_activate";
            this.btn_activate.Size = new System.Drawing.Size(150, 34);
            this.btn_activate.TabIndex = 5;
            this.btn_activate.Text = "Сделать активным";
            this.btn_activate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_activate.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_activate.BackColor = System.Drawing.Color.White;
            this.btn_activate.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_activate.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_activate.UseVisualStyleBackColor = false;
            // 
            // btn_delete
            // 
            this.btn_delete.Location = new System.Drawing.Point(778, 380);
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Size = new System.Drawing.Size(100, 34);
            this.btn_delete.TabIndex = 6;
            this.btn_delete.Text = "Удалить";
            this.btn_delete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_delete.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_delete.BackColor = System.Drawing.Color.White;
            this.btn_delete.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_delete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_delete.UseVisualStyleBackColor = false;
            // 
            // tab_fav
            // 
            this.tab_fav.Name = "tab_fav";
            this.tab_fav.TabIndex = 1;
            this.tab_fav.Text = "Избранное";
            this.tab_fav.Padding = new System.Windows.Forms.Padding(3);
            this.tab_fav.BackColor = System.Drawing.Color.White;
            // 
            // dgv_fav
            // 
            this.dgv_fav.Location = new System.Drawing.Point(8, 8);
            this.dgv_fav.Name = "dgv_fav";
            this.dgv_fav.Size = new System.Drawing.Size(884, 360);
            this.dgv_fav.TabIndex = 0;
            this.dgv_fav.AllowUserToAddRows = false;
            this.dgv_fav.AllowUserToDeleteRows = false;
            this.dgv_fav.ReadOnly = true;
            this.dgv_fav.RowHeadersVisible = false;
            this.dgv_fav.MultiSelect = false;
            this.dgv_fav.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_fav.BackgroundColor = System.Drawing.Color.White;
            this.dgv_fav.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // 
            // btn_fav_open
            // 
            this.btn_fav_open.Location = new System.Drawing.Point(8, 380);
            this.btn_fav_open.Name = "btn_fav_open";
            this.btn_fav_open.Size = new System.Drawing.Size(150, 34);
            this.btn_fav_open.TabIndex = 1;
            this.btn_fav_open.Text = "Открыть";
            this.btn_fav_open.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_fav_open.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_fav_open.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_fav_open.ForeColor = System.Drawing.Color.White;
            this.btn_fav_open.FlatAppearance.BorderSize = 0;
            this.btn_fav_open.UseVisualStyleBackColor = false;
            // 
            // btn_fav_remove
            // 
            this.btn_fav_remove.Location = new System.Drawing.Point(166, 380);
            this.btn_fav_remove.Name = "btn_fav_remove";
            this.btn_fav_remove.Size = new System.Drawing.Size(200, 34);
            this.btn_fav_remove.TabIndex = 2;
            this.btn_fav_remove.Text = "Убрать из избранного";
            this.btn_fav_remove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_fav_remove.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_fav_remove.BackColor = System.Drawing.Color.White;
            this.btn_fav_remove.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_fav_remove.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_fav_remove.UseVisualStyleBackColor = false;
            // 
            // CabinetForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.ClientSize = new System.Drawing.Size(940, 580);
            this.Controls.Add(this.lbl_user);
            this.Controls.Add(this.lbl_stats);
            this.Controls.Add(this.tc_cab);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "CabinetForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Личный кабинет";
            this.tc_cab.Controls.Add(this.tab_my);
            this.tab_my.Controls.Add(this.dgv_my);
            this.tab_my.Controls.Add(this.btn_new);
            this.tab_my.Controls.Add(this.btn_open);
            this.tab_my.Controls.Add(this.btn_edit);
            this.tab_my.Controls.Add(this.btn_sold);
            this.tab_my.Controls.Add(this.btn_activate);
            this.tab_my.Controls.Add(this.btn_delete);
            this.tc_cab.Controls.Add(this.tab_fav);
            this.tab_fav.Controls.Add(this.dgv_fav);
            this.tab_fav.Controls.Add(this.btn_fav_open);
            this.tab_fav.Controls.Add(this.btn_fav_remove);
            this.tc_cab.ResumeLayout(false);
            this.tab_my.ResumeLayout(false);
            this.tab_my.PerformLayout();
            this.tab_fav.ResumeLayout(false);
            this.tab_fav.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_my)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_fav)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lbl_user;
        private System.Windows.Forms.Label lbl_stats;
        private System.Windows.Forms.TabControl tc_cab;
        private System.Windows.Forms.TabPage tab_my;
        private System.Windows.Forms.DataGridView dgv_my;
        private System.Windows.Forms.Button btn_new;
        private System.Windows.Forms.Button btn_open;
        private System.Windows.Forms.Button btn_edit;
        private System.Windows.Forms.Button btn_sold;
        private System.Windows.Forms.Button btn_activate;
        private System.Windows.Forms.Button btn_delete;
        private System.Windows.Forms.TabPage tab_fav;
        private System.Windows.Forms.DataGridView dgv_fav;
        private System.Windows.Forms.Button btn_fav_open;
        private System.Windows.Forms.Button btn_fav_remove;
    }
}
