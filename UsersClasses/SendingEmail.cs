using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PK16.UsersClasses
{
    internal class SendingEmail
    {
        private InfoEmail InfoEmail { get; set; }

        public SendingEmail(InfoEmail infoEmail)
        {
            InfoEmail = infoEmail ??
                throw new ArgumentException(nameof(infoEmail));
        }

        public void Send()
        {
            try
            {
                SmtpClient mySmtpClient = new SmtpClient(InfoEmail.SmtpClientAdress);

                mySmtpClient.UseDefaultCredentials = false;
                mySmtpClient.EnableSsl = true;

                if (InfoEmail.Port != -1)
                    mySmtpClient.Port = InfoEmail.Port;

                NetworkCredential basicAuthentivationInfo = new NetworkCredential(
                    InfoEmail.EmailAdressForm.EmailAdress,
                    InfoEmail.EmailPassword);

                mySmtpClient.Credentials = basicAuthentivationInfo;

                MailAddress from = new MailAddress(
                    InfoEmail.EmailAdressForm.EmailAdress,
                    InfoEmail.EmailAdressForm.Name);

                MailAddress to = new MailAddress(
                    InfoEmail.EmailAdressTo.EmailAdress,
                    InfoEmail.EmailAdressTo.Name);

                MailMessage myMeil = new MailMessage(from, to);

                MailAddress replyTo = new MailAddress(InfoEmail.EmailAdressForm.EmailAdress);
                myMeil.ReplyToList.Add(replyTo);

                Encoding encoding = Encoding.UTF8;

                myMeil.Subject = InfoEmail.Subject;
                myMeil.SubjectEncoding = encoding;

                myMeil.Body = InfoEmail.Body;
                myMeil.BodyEncoding = encoding;

                mySmtpClient.Send(myMeil);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
