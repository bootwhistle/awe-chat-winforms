namespace WinFormsApp1
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.nameLabel = new Label();
            this.nameTextBox = new TextBox();
            this.rememberMeCheckBox = new CheckBox();
            this.enterChatButton = new Button();
            this.SuspendLayout();

            // nameLabel
            this.nameLabel.AutoSize = true;
            this.nameLabel.Location = new Point(60, 120);
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.Size = new Size(42, 15);
            this.nameLabel.Text = "Name";

            // nameTextBox
            this.nameTextBox.Location = new Point(110, 117);
            this.nameTextBox.Name = "nameTextBox";
            this.nameTextBox.Size = new Size(180, 23);

            // rememberMeCheckBox
            this.rememberMeCheckBox.AutoSize = true;
            this.rememberMeCheckBox.Location = new Point(300, 119);
            this.rememberMeCheckBox.Name = "rememberMeCheckBox";
            this.rememberMeCheckBox.Size = new Size(94, 19);
            this.rememberMeCheckBox.Text = "Remember Me";

            // enterChatButton
            this.enterChatButton.Location = new Point(160, 165);
            this.enterChatButton.Name = "enterChatButton";
            this.enterChatButton.Size = new Size(120, 30);
            this.enterChatButton.Text = "Enter Chat";
            this.enterChatButton.Click += new EventHandler(this.EnterChatButton_Click);

            // LoginForm
            this.ClientSize = new Size(450, 300);
            this.Controls.Add(this.nameLabel);
            this.Controls.Add(this.nameTextBox);
            this.Controls.Add(this.rememberMeCheckBox);
            this.Controls.Add(this.enterChatButton);
            this.Name = "LoginForm";
            this.Text = "LoginForm";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label nameLabel;
        private TextBox nameTextBox;
        private CheckBox rememberMeCheckBox;
        private Button enterChatButton;
    }
}
