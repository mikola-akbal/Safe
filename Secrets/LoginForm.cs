using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
			Storage.Encryption.Password = PasswordTextBox.Text;

			var OpenResult = Storage.File.Open();

			if (OpenResult == Storage.File.OpenResult.Error)
			{
				MessageBox.Show("Mae but̆ pomilkovȋy parol̆", "Kriptografic̩na pomilka", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			Hide();

			var MainForm = new MainForm();
			MainForm.Show();
		}
	}
}
