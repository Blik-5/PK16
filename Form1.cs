using System;
using System.Linq;
using System.Net;
using System.Windows.Forms;
using PK16.UsersClasses;

namespace PK16
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            textBoxEmail.Text = "svet26102001@mail.ru";
            textBoxName.Text = "Светлана Сидорова";
            comboBoxService.SelectedIndex = 0;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void buttonSend_Click(object sender, EventArgs e)
        {
            if (IsNullOrWriteSpaceTextBox())
                return;

            try
            {
                SendingEmail sendingEmail = new SendingEmail(
                SetInfoEmail(
                    comboBoxService.SelectedItem.ToString() == "GMail" ?
                    EmailsTypes.GMail : 
                    EmailsTypes.MailRu));

                sendingEmail.Send();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return;
            }

            MessageBox.Show("Письмо отправлено!");

            TextBoxCleaning();
        }

        private bool IsNullOrWriteSpaceTextBox()
        {
            if (string.IsNullOrWhiteSpace(textBoxEmail.Text) ||
                string.IsNullOrWhiteSpace(textBoxName.Text) ||
                string.IsNullOrWhiteSpace(textBoxSubject.Text) ||
                string.IsNullOrWhiteSpace(textBoxBody.Text))
            {
                MessageBox.Show("Заполните все поля!");
                return true;
            }
            return false;
        }

        private void TextBoxCleaning()
        {
            DialogResult result = MessageBox.Show("Очистить все поля ввода?", 
                "Сообщение",
                MessageBoxButtons.YesNo);
            if (DialogResult.Yes == result)
                foreach (TextBox textBox in Controls.OfType<TextBox>())
                    textBox.Text = "";
        }

        private InfoEmail SetInfoEmail(EmailsTypes type)
        {
            StringPair toInfo = new StringPair(textBoxEmail.Text, textBoxName.Text);
            string subject = textBoxSubject.Text;
            string body = $"{DateTime.Now} \n" +
                $"{Dns.GetHostName()} \n" +
                $"{Dns.GetHostAddresses(Dns.GetHostName()).First()} \n" +
                $"{textBoxBody.Text}";

            if (type == EmailsTypes.GMail)
                return new InfoGMail(toInfo, subject, body);
            else
                return new InfoMailRu(toInfo, subject, body);
        }
    }
}
