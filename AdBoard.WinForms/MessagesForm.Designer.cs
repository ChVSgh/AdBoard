namespace WindowsFormsApp
{
    partial class MessagesForm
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
            this.lbl_dialogs = new System.Windows.Forms.Label();
            this.lb_dialogs = new System.Windows.Forms.ListBox();
            this.lbl_chat = new System.Windows.Forms.Label();
            this.rtb_chat = new System.Windows.Forms.RichTextBox();
            this.tb_message = new System.Windows.Forms.TextBox();
            this.btn_send = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lbl_dialogs
            // 
            this.lbl_dialogs.AutoSize = true;
            this.lbl_dialogs.Location = new System.Drawing.Point(16, 12);
            this.lbl_dialogs.Name = "lbl_dialogs";
            this.lbl_dialogs.TabIndex = 0;
            this.lbl_dialogs.Text = "Диалоги";
            this.lbl_dialogs.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            // 
            // lb_dialogs
            // 
            this.lb_dialogs.Location = new System.Drawing.Point(16, 36);
            this.lb_dialogs.Name = "lb_dialogs";
            this.lb_dialogs.Size = new System.Drawing.Size(290, 440);
            this.lb_dialogs.TabIndex = 1;
            this.lb_dialogs.FormattingEnabled = true;
            this.lb_dialogs.ItemHeight = 17;
            // 
            // lbl_chat
            // 
            this.lbl_chat.AutoSize = false;
            this.lbl_chat.Location = new System.Drawing.Point(322, 12);
            this.lbl_chat.Name = "lbl_chat";
            this.lbl_chat.Size = new System.Drawing.Size(562, 22);
            this.lbl_chat.TabIndex = 2;
            this.lbl_chat.Text = "Выберите диалог";
            this.lbl_chat.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            // 
            // rtb_chat
            // 
            this.rtb_chat.Location = new System.Drawing.Point(322, 36);
            this.rtb_chat.Name = "rtb_chat";
            this.rtb_chat.Size = new System.Drawing.Size(562, 400);
            this.rtb_chat.TabIndex = 3;
            this.rtb_chat.BackColor = System.Drawing.Color.White;
            this.rtb_chat.ReadOnly = true;
            this.rtb_chat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // 
            // tb_message
            // 
            this.tb_message.Location = new System.Drawing.Point(322, 446);
            this.tb_message.Name = "tb_message";
            this.tb_message.Size = new System.Drawing.Size(462, 56);
            this.tb_message.TabIndex = 4;
            this.tb_message.Multiline = true;
            // 
            // btn_send
            // 
            this.btn_send.Location = new System.Drawing.Point(792, 446);
            this.btn_send.Name = "btn_send";
            this.btn_send.Size = new System.Drawing.Size(92, 56);
            this.btn_send.TabIndex = 5;
            this.btn_send.Text = "Отправить";
            this.btn_send.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_send.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btn_send.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
            this.btn_send.ForeColor = System.Drawing.Color.White;
            this.btn_send.FlatAppearance.BorderSize = 0;
            this.btn_send.UseVisualStyleBackColor = false;
            // 
            // MessagesForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.ClientSize = new System.Drawing.Size(900, 540);
            this.Controls.Add(this.lbl_dialogs);
            this.Controls.Add(this.lb_dialogs);
            this.Controls.Add(this.lbl_chat);
            this.Controls.Add(this.rtb_chat);
            this.Controls.Add(this.tb_message);
            this.Controls.Add(this.btn_send);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "MessagesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Личные сообщения";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lbl_dialogs;
        private System.Windows.Forms.ListBox lb_dialogs;
        private System.Windows.Forms.Label lbl_chat;
        private System.Windows.Forms.RichTextBox rtb_chat;
        private System.Windows.Forms.TextBox tb_message;
        private System.Windows.Forms.Button btn_send;
    }
}
