using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Mail;

namespace SalovPr05.UsersClasses
{
    public class SedingEmail
    {
        private InfoEmail InfoEmailSending { get; set; }

        public SedingEmail(InfoEmail infoEmailSending)
        {
            InfoEmailSending = infoEmailSending ?? throw new ArgumentNullException(nameof(infoEmailSending));
        }

        public void Send()
        {
            try
            {
                SmtpClient mySmtpClient = new SmtpClient(InfoEmailSending.SmtpClientAdress);
                mySmtpClient.UseDefaultCredentials = false;
                mySmtpClient.EnableSsl = true;

                if(InfoEmailSending.Port != -1)
                {
                    mySmtpClient.Port = InfoEmailSending.Port;
                }

                NetworkCredential basicAthenticationInfo = new NetworkCredential(
                    InfoEmailSending.EmailAdressFrom.EmailAdress,
                    InfoEmailSending.EmailPassword);

                mySmtpClient.Credentials = basicAthenticationInfo;

                MailAddress from = new MailAddress(
                    InfoEmailSending.EmailAdressFrom.EmailAdress,
                    InfoEmailSending.EmailAdressFrom.Name
                    );
                MailAddress to = new MailAddress(
                    InfoEmailSending.EmailAdressTo.EmailAdress,
                    InfoEmailSending.EmailAdressTo.Name
                    );

                MailMessage myMail = new MailMessage(from, to);

                MailAddress replyTo =
                    new MailAddress(InfoEmailSending.EmailAdressFrom.EmailAdress);
                myMail.ReplyToList.Add(replyTo);

                Encoding encoding = Encoding.UTF8;

                myMail.Subject = InfoEmailSending.Subject;
                myMail.SubjectEncoding = encoding;

                myMail.Body = InfoEmailSending.Body;
                myMail.BodyEncoding = encoding;

                mySmtpClient.Send(myMail);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
