using System;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace Secrets
{
	public partial class LoginForm : Form
	{
		public LoginForm()
		{
			InitializeComponent();
		}

		private void CloseButton_Click(object sender, EventArgs e)
		{
			Application.Exit();
		}

		private void LoginForm_FormClosed(object sender, FormClosedEventArgs e)
		{
			Application.Exit();
		}

		private void EnterButton_Click(object sender, EventArgs e)
		{
			Encryption.SetPassword(PasswordTextBox.Text);

			try
			{
				File.Open();
			}
			catch (CryptographicException CryptographicException)
			{
				MessageBox.Show(CryptographicException.Message, "Криптографическое исключение", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			Hide();

			var MainForm = new MainForm();
			MainForm.Show();
		}
	}
}
