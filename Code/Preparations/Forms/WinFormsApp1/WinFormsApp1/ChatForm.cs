using System.Text;

namespace WinFormsApp1
{
    public partial class ChatForm : Form
    {
        private readonly string userName;

        public ChatForm(string userName)
        {
            InitializeComponent();
            this.userName = userName;
            Text = "Awesome Chat";
        }

        private void SendButton_Click(object sender, EventArgs e)
        {
            string message = messageTextBox.Text.Trim();
            if (string.IsNullOrEmpty(message))
            {
                return;
            }

            byte[] messageBytes = Encoding.Unicode.GetBytes(message);
            Program.SendMessage(messageBytes);

            AppendToHistory(message);
            messageTextBox.Clear();
        }

        private void AppendToHistory(string message)
        {
            historyTextBox.AppendText(message + Environment.NewLine);
        }
    }
}
