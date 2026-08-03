namespace WinFormsApp1
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            PrefillRememberedName();
        }

        private void PrefillRememberedName()
        {
            string? rememberedName = NamePersistenceService.Load();
            if (!string.IsNullOrEmpty(rememberedName))
            {
                nameTextBox.Text = rememberedName;
                rememberMeCheckBox.Checked = true;
            }
        }

        private void EnterChatButton_Click(object sender, EventArgs e)
        {
            string name = nameTextBox.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Please enter your name before entering the chat.", "Name required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (rememberMeCheckBox.Checked)
            {
                NamePersistenceService.Save(name);
            }
            else
            {
                NamePersistenceService.Clear();
            }

            ChatForm chatForm = new(name);
            chatForm.FormClosed += (s, args) => Close();
            chatForm.Show();
            Hide();
        }
    }
}
