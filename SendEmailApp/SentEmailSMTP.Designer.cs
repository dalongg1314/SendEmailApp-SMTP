namespace SendEmailApp
{
    partial class SentEmailSMTP
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SentEmailSMTP));
            lblFrom = new Label();
            txtFrom = new TextBox();
            txtPassword = new TextBox();
            lblPassword = new Label();
            txtTo = new TextBox();
            lblTo = new Label();
            txtSubject = new TextBox();
            lblSubject = new Label();
            txtAttachment = new TextBox();
            lblAttachment = new Label();
            txtBody = new TextBox();
            lblContent = new Label();
            btnBrowse = new Button();
            btnSend = new Button();
            SuspendLayout();
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.Font = new Font("Segoe UI", 10.875F, FontStyle.Bold);
            lblFrom.Location = new Point(12, 56);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(144, 40);
            lblFrom.TabIndex = 0;
            lblFrom.Text = "Email gửi";
            // 
            // txtFrom
            // 
            txtFrom.Location = new Point(316, 53);
            txtFrom.Name = "txtFrom";
            txtFrom.Size = new Size(726, 47);
            txtFrom.TabIndex = 1;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(316, 121);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(726, 47);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10.875F, FontStyle.Bold);
            lblPassword.Location = new Point(12, 124);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(211, 40);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "App Password";
            // 
            // txtTo
            // 
            txtTo.Location = new Point(316, 189);
            txtTo.Name = "txtTo";
            txtTo.Size = new Size(726, 47);
            txtTo.TabIndex = 5;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Font = new Font("Segoe UI", 10.875F, FontStyle.Bold);
            lblTo.Location = new Point(12, 192);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(168, 40);
            lblTo.TabIndex = 4;
            lblTo.Text = "Email nhận";
            // 
            // txtSubject
            // 
            txtSubject.Location = new Point(316, 257);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(726, 47);
            txtSubject.TabIndex = 7;
            // 
            // lblSubject
            // 
            lblSubject.AutoSize = true;
            lblSubject.Font = new Font("Segoe UI", 10.875F, FontStyle.Bold);
            lblSubject.Location = new Point(12, 260);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(118, 40);
            lblSubject.TabIndex = 6;
            lblSubject.Text = "Tiêu đề";
            // 
            // txtAttachment
            // 
            txtAttachment.Location = new Point(316, 325);
            txtAttachment.Name = "txtAttachment";
            txtAttachment.ReadOnly = true;
            txtAttachment.Size = new Size(476, 47);
            txtAttachment.TabIndex = 9;
            // 
            // lblAttachment
            // 
            lblAttachment.AutoSize = true;
            lblAttachment.Font = new Font("Segoe UI", 10.875F, FontStyle.Bold);
            lblAttachment.Location = new Point(12, 328);
            lblAttachment.Name = "lblAttachment";
            lblAttachment.Size = new Size(204, 40);
            lblAttachment.TabIndex = 8;
            lblAttachment.Text = "Tệp đính kèm";
            // 
            // txtBody
            // 
            txtBody.Location = new Point(316, 393);
            txtBody.Multiline = true;
            txtBody.Name = "txtBody";
            txtBody.ScrollBars = ScrollBars.Vertical;
            txtBody.Size = new Size(726, 315);
            txtBody.TabIndex = 11;
            // 
            // lblContent
            // 
            lblContent.AutoSize = true;
            lblContent.Font = new Font("Segoe UI", 10.875F, FontStyle.Bold);
            lblContent.Location = new Point(12, 396);
            lblContent.Name = "lblContent";
            lblContent.Size = new Size(146, 40);
            lblContent.TabIndex = 10;
            lblContent.Text = "Nội dung";
            // 
            // btnBrowse
            // 
            btnBrowse.BackColor = Color.DarkOrange;
            btnBrowse.Location = new Point(798, 318);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(244, 60);
            btnBrowse.TabIndex = 12;
            btnBrowse.Text = "Tệp đính kèm";
            btnBrowse.UseVisualStyleBackColor = false;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // btnSend
            // 
            btnSend.BackColor = Color.LimeGreen;
            btnSend.ForeColor = Color.White;
            btnSend.Location = new Point(798, 726);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(244, 60);
            btnSend.TabIndex = 13;
            btnSend.Text = "Gửi Email";
            btnSend.UseVisualStyleBackColor = false;
            btnSend.Click += btnSend_Click;
            // 
            // SentEmailSMTP
            // 
            AutoScaleDimensions = new SizeF(192F, 192F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FloralWhite;
            ClientSize = new Size(1054, 803);
            Controls.Add(btnSend);
            Controls.Add(btnBrowse);
            Controls.Add(txtBody);
            Controls.Add(lblContent);
            Controls.Add(txtAttachment);
            Controls.Add(lblAttachment);
            Controls.Add(txtSubject);
            Controls.Add(lblSubject);
            Controls.Add(txtTo);
            Controls.Add(lblTo);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(txtFrom);
            Controls.Add(lblFrom);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "SentEmailSMTP";
            Text = "SentEmailSMTP";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFrom;
        private TextBox txtFrom;
        private TextBox txtPassword;
        private Label lblPassword;
        private TextBox txtTo;
        private Label lblTo;
        private TextBox txtSubject;
        private Label lblSubject;
        private TextBox txtAttachment;
        private Label lblAttachment;
        private TextBox txtBody;
        private Label lblContent;
        private Button btnBrowse;
        private Button btnSend;
    }
}