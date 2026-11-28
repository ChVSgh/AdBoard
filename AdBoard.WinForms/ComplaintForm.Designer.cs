namespace WindowsFormsApp
{
    partial class ComplaintForm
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
            this.lbl_reason = new System.Windows.Forms.Label();
            this.cb_reason = new System.Windows.Forms.ComboBox();
            this.lbl_comment = new System.Windows.Forms.Label();
            this.tb_comment = new System.Windows.Forms.TextBox();
            this.btn_send = new System.Windows.Forms.Button();
            this.btn_cancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbl_reason
            // 
            this.lbl_reason.AutoSize = true;
            this.lbl_reason.Location = new System.Drawing.Point(16, 14);
            this.lbl_reason.Name = "lbl_reason";
            this.lbl_reason.TabIndex = 0;
            this.lbl_reason.Text = "Причина жалобы *";
            // 
            // cb_reason
            // 
            this.cb_reason.Location = new System.Drawing.Point(16, 36);
            this.cb_reason.Name = "cb_reason";
            this.cb_reason.Size = new System.Drawing.Size(388, 27);
            this.cb_reason.TabIndex = 1;
            this.cb_reason.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cb_reason.FormattingEnabled = true;
            // 
            // lbl_comment
            // 
            this.lbl_comment.AutoSize = true;
            this.lbl_comment.Location = new System.Drawing.Point(16, 76);
            this.lbl_comment.Name = "lbl_comment";
            this.lbl_comment.TabIndex = 2;
            this.lbl_comment.Text = "Комментарий (необязательно)";
            // 
            // tb_comment
            // 
            this.tb_comment.Location = new System.Drawing.Point(16, 98);
            this.tb_comment.Name = "tb_comment";
            this.tb_comment.Size = new System.Drawing.Size(388, 110);
            this.tb_comment.TabIndex = 3;
            this.tb_comment.Multiline = true;
            // 
            // btn_send
            // 
            this.btn_send.Location = new System.Drawing.Point(190, 230);
            this.btn_send.Name = "btn_send";
            this.btn_send.Size = new System.Drawing.Size(130, 38);
            this.btn_send.TabIndex = 4;
            this.btn_send.Text = "Отправить";
            this.btn_send.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_send.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_send.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_send.ForeColor = System.Drawing.Color.White;
            this.btn_send.FlatAppearance.BorderSize = 0;
            this.btn_send.UseVisualStyleBackColor = false;
            // 
            // btn_cancel
            // 
            this.btn_cancel.Location = new System.Drawing.Point(328, 230);
            this.btn_cancel.Name = "btn_cancel";
            this.btn_cancel.Size = new System.Drawing.Size(76, 38);
            this.btn_cancel.TabIndex = 5;
            this.btn_cancel.Text = "Отмена";
            this.btn_cancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_cancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_cancel.BackColor = System.Drawing.Color.White;
            this.btn_cancel.ForeColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_cancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_cancel.UseVisualStyleBackColor = false;
            // 
            // ComplaintForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.ClientSize = new System.Drawing.Size(420, 290);
            this.Controls.Add(this.lbl_reason);
            this.Controls.Add(this.cb_reason);
            this.Controls.Add(this.lbl_comment);
            this.Controls.Add(this.tb_comment);
            this.Controls.Add(this.btn_send);
            this.Controls.Add(this.btn_cancel);
            this.CancelButton = this.btn_cancel;
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "ComplaintForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Жалоба на объявление";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lbl_reason;
        private System.Windows.Forms.ComboBox cb_reason;
        private System.Windows.Forms.Label lbl_comment;
        private System.Windows.Forms.TextBox tb_comment;
        private System.Windows.Forms.Button btn_send;
        private System.Windows.Forms.Button btn_cancel;
    }
}
