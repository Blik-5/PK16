using System;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Tab;

namespace PK16.UsersClasses
{
    public class InfoGMail : InfoEmail
    {
        public InfoGMail(StringPair emailAdressTo, string subject, string body)
            : base(emailAdressTo, subject, body)
        {
            SmtpClientAdress = "smtp.gmail.com";

            EmailAdressForm = new StringPair("svet26102001@gmail.com", "Света Сидорова");
            EmailPassword = "bqlewhkehdfkkodh";
            Port = 587;
        }
    }
}
