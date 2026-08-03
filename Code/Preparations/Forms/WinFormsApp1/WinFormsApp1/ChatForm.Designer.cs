namespace WinFormsApp1
{
    partial class ChatForm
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
            this.historyTextBox = new TextBox();
            this.messageLabel = new Label();
            this.messageTextBox = new TextBox();
            this.sendButton = new Button();
            this.SuspendLayout();

            // historyTextBox
            this.historyTextBox.Location = new Point(12, 12);
            this.historyTextBox.Multiline = true;
            this.historyTextBox.Name = "historyTextBox";
            this.historyTextBox.ReadOnly = true;
            this.historyTextBox.ScrollBars = ScrollBars.Vertical;
            this.historyTextBox.Size = new Size(410, 400);
            this.historyTextBox.TabStop = false;

            // messageLabel
            this.messageLabel.AutoSize = true;
            this.messageLabel.Location = new Point(12, 425);
            this.messageLabel.Name = "messageLabel";
            this.messageLabel.Size = new Size(110, 15);
            this.messageLabel.Text = "Enter Your Message:";

            // messageTextBox
            this.messageTextBox.Location = new Point(12, 445);
            this.messageTextBox.Multiline = true;
            this.messageTextBox.Name = "messageTextBox";
            this.messageTextBox.Size = new Size(410, 60);

            // sendButton
            this.sendButton.Location = new Point(347, 515);
            this.sendButton.Name = "sendButton";
            this.sendButton.Size = new Size(75, 25);
            this.sendButton.Text = "Send";
            this.sendButton.Click += new EventHandler(this.SendButton_Click);

            // ChatForm
            this.ClientSize = new Size(434, 555);
            this.Controls.Add(this.historyTextBox);
            this.Controls.Add(this.messageLabel);
            this.Controls.Add(this.messageTextBox);
            this.Controls.Add(this.sendButton);
            this.Name = "ChatForm";
            this.Text = "Awesome Chat";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private TextBox historyTextBox;
        private Label messageLabel;
        private TextBox messageTextBox;
        private Button sendButton;
    }
}
