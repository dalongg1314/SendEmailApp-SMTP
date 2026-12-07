using System;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Windows.Forms;

namespace SendEmailApp
{
    public partial class SentEmailSMTP : Form
    {
        public SentEmailSMTP()
        {
            InitializeComponent();
            txtPassword.UseSystemPasswordChar = true;
            txtAttachment.ReadOnly = true;
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn tệp đính kèm";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtAttachment.Text = ofd.FileName;
                }
            }
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFrom.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text) ||
                string.IsNullOrWhiteSpace(txtTo.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Email gửi, App Password và Email nhận.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                btnSend.Enabled = false;
                btnSend.Text = "Đang gửi...";

                using (MailMessage mail = new MailMessage())
                {
                    mail.From = new MailAddress(txtFrom.Text.Trim());
                    mail.To.Add(txtTo.Text.Trim());

                    mail.Subject = txtSubject.Text;
                    mail.SubjectEncoding = Encoding.UTF8;

                    mail.Body = txtBody.Text;
                    mail.BodyEncoding = Encoding.UTF8;
                    mail.IsBodyHtml = false;

                    if (!string.IsNullOrWhiteSpace(txtAttachment.Text))
                    {
                        Attachment attachment = new Attachment(txtAttachment.Text);
                        mail.Attachments.Add(attachment);
                    }

                    using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                    {
                        smtp.EnableSsl = true;
                        smtp.UseDefaultCredentials = false;
                        smtp.Credentials = new NetworkCredential(
                            txtFrom.Text.Trim(),
                            txtPassword.Text.Trim()
                        );

                        await smtp.SendMailAsync(mail);
                    }
                }

                MessageBox.Show("Gửi email thành công!", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi gửi email: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSend.Enabled = true;
                btnSend.Text = "Gửi Email";
            }
        }
    }
}