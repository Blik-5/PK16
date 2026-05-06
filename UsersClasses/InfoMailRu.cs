using System;

namespace PK16.UsersClasses
{
    internal class InfoMailRu : InfoEmail
    {
        public InfoMailRu(StringPair emailAdressTo, string subject, string body)
            : base(emailAdressTo, subject, body)
        {
            SmtpClientAdress = "smtp.mail.ru";

            EmailAdressForm = new StringPair("svet26102001@mail.ru", "Светлана Сидорова");
            EmailPassword = "ocdNlWsEGDqJyJHdIsOu";
            Port = -1;
        }
    }
}
