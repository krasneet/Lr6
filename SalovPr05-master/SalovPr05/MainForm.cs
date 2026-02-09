using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SalovPr05.UsersClasses;

namespace SalovPr05
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            textBoxEmail.Text = "task_code_development@list.ru";
            textBoxName.Text = "Анто Игоревич";
            comboBoxService.SelectedIndex = 0;
        }

        private bool IsNullOrWhiteSpaceTextBox()
        {
            if(string.IsNullOrWhiteSpace(textBoxEmail.Text) ||
               string.IsNullOrWhiteSpace(textBoxName.Text) ||
               string.IsNullOrWhiteSpace(textBoxSubject.Text) ||
               string.IsNullOrWhiteSpace(textBoxBody.Text)  )
            {
                MessageBox.Show("Заполните все поля!");
                return true;
            }
            return false;
        }

        private void TextBoxIsCleaning()
        {
            DialogResult result = MessageBox.Show("Очистить поля ввода?",
                "Сообщение",
                MessageBoxButtons.YesNo);
            if(DialogResult.Yes == result)
            {
                foreach (TextBox textBox in Controls.OfType<TextBox>())
                    textBox.Text = "";
            }
        }

        private InfoEmail SetInfoEmail(EmailTypes types)
        {
            StringPair toInfo = new StringPair(textBoxEmail.Text, textBoxName.Text);
            string subject = textBoxSubject.Text;
            string body = $"{DateTime.Now}\n" + 
                $"{Dns.GetHostName()}\n"+
                $"{Dns.GetHostAddresses(Dns.GetHostName()).First()} \n"+
                $"{textBoxBody.Text}";

            if(types == EmailTypes.Gmail)
                return new InfoGMail(toInfo, subject, body);
            else 
                return new InfoMailRu(toInfo, subject, body); 
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void buttonSend_Click(object sender, EventArgs e)
        {
            if(IsNullOrWhiteSpaceTextBox())
               return;
            try
            {
                SedingEmail sedingEmail = new SedingEmail(
                    SetInfoEmail(
                        comboBoxService.SelectedItem.ToString() == "GMail" ?
                        EmailTypes.Gmail :
                        EmailTypes.MailRu   ));
                sedingEmail.Send();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }
            MessageBox.Show("Письмо отправлено!");

            TextBoxIsCleaning();
        }
    }
}
