using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalovPr05.UsersClasses
{
    public class InfoMailRu : InfoEmail
    {
        public InfoMailRu(StringPair emailAdressTo, string subject, string body) : base(emailAdressTo, subject, body)
        {
            SmtpClientAdress = "smtp.mail.ru";
            EmailAdressFrom = new StringPair("danya.salov.14@mail.ru", "Салов Д.М");
            EmailPassword = "l8XswWMKFPmoEeg3XaZ5";
            Port = -1;
        }
    }
}
