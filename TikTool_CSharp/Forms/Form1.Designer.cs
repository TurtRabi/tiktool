namespace TikTool_CSharp.Forms
{
    partial class Form1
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

        private void InitializeComponent()
        {
            txtUrl = new TextBox();
            cmbService = new ComboBox();
            picCaptcha = new PictureBox();
            txtCaptcha = new TextBox();
            btnSubmitCaptcha = new Button();
            btnStart = new Button();
            btnStop = new Button();
            txtLog = new RichTextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)picCaptcha).BeginInit();
            SuspendLayout();
            // 
            // txtUrl
            // 
            txtUrl.Location = new Point(12, 25);
            txtUrl.Name = "txtUrl";
            txtUrl.Size = new Size(433, 23);
            txtUrl.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 7);
            label1.Name = "label1";
            label1.Size = new Size(102, 15);
            label1.TabIndex = 6;
            label1.Text = "TikTok Video URL:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 55);
            label3.Name = "label3";
            label3.Size = new Size(83, 15);
            label3.TabIndex = 10;
            label3.Text = "Chọn dịch vụ:";
            // 
            // cmbService
            // 
            cmbService.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbService.FormattingEnabled = true;
            cmbService.Items.AddRange(new object[] { "Views", "Hearts", "Followers", "Shares", "Favorites", "Comments Hearts", "Live Stream", "Repost" });
            cmbService.Location = new Point(12, 73);
            cmbService.Name = "cmbService";
            cmbService.Size = new Size(433, 23);
            cmbService.TabIndex = 9;
            // 
            // picCaptcha
            // 
            picCaptcha.BorderStyle = BorderStyle.FixedSingle;
            picCaptcha.Location = new Point(12, 110);
            picCaptcha.Name = "picCaptcha";
            picCaptcha.Size = new Size(200, 80);
            picCaptcha.SizeMode = PictureBoxSizeMode.StretchImage;
            picCaptcha.TabIndex = 1;
            picCaptcha.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(218, 110);
            label2.Name = "label2";
            label2.Size = new Size(84, 15);
            label2.TabIndex = 7;
            label2.Text = "Nhập Captcha:";
            // 
            // txtCaptcha
            // 
            txtCaptcha.Location = new Point(218, 128);
            txtCaptcha.Name = "txtCaptcha";
            txtCaptcha.Size = new Size(227, 23);
            txtCaptcha.TabIndex = 2;
            // 
            // btnSubmitCaptcha
            // 
            btnSubmitCaptcha.Location = new Point(218, 158);
            btnSubmitCaptcha.Name = "btnSubmitCaptcha";
            btnSubmitCaptcha.Size = new Size(227, 32);
            btnSubmitCaptcha.TabIndex = 3;
            btnSubmitCaptcha.Text = "Xác nhận Captcha";
            btnSubmitCaptcha.UseVisualStyleBackColor = true;
            // 
            // btnStart
            // 
            btnStart.Location = new Point(12, 200);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(210, 35);
            btnStart.TabIndex = 4;
            btnStart.Text = "BẮT ĐẦU CHẠY";
            btnStart.UseVisualStyleBackColor = true;
            // 
            // btnStop
            // 
            btnStop.Enabled = false;
            btnStop.Location = new Point(235, 200);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(210, 35);
            btnStop.TabIndex = 11;
            btnStop.Text = "DỪNG LẠI";
            btnStop.UseVisualStyleBackColor = true;
            // 
            // txtLog
            // 
            txtLog.BackColor = Color.Black;
            txtLog.ForeColor = Color.Lime;
            txtLog.Location = new Point(12, 245);
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.Size = new Size(433, 111);
            txtLog.TabIndex = 5;
            txtLog.Text = "";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(457, 368);
            Controls.Add(btnStop);
            Controls.Add(label3);
            Controls.Add(cmbService);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtLog);
            Controls.Add(btnStart);
            Controls.Add(btnSubmitCaptcha);
            Controls.Add(txtCaptcha);
            Controls.Add(picCaptcha);
            Controls.Add(txtUrl);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            Text = "TikTool C# - Zefoy Automation";
            ((System.ComponentModel.ISupportInitialize)picCaptcha).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.TextBox txtUrl;
        private System.Windows.Forms.ComboBox cmbService;
        private System.Windows.Forms.PictureBox picCaptcha;
        private System.Windows.Forms.TextBox txtCaptcha;
        private System.Windows.Forms.Button btnSubmitCaptcha;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.RichTextBox txtLog;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}
