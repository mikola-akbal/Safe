using System;
using System.Windows.Forms;

namespace Secrets
{
	public partial class ChangePasswordForm : Form
	{
		public ChangePasswordForm()
		{
			InitializeComponent();
		}

		private void CloseButton_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void ChangeButton_Click(object sender, EventArgs e)
		{
			if (Storage.Encryption.Password != PreviousTextBox.Text)
			{
				MessageBox.Show("Poperedniy parol̆ ne spivpadae", "Pomilka", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			if (ConfirmTextBox.Text != NewTextBox.Text)
			{
				MessageBox.Show("Pidtverdz̈ennă ta novȋy parol̆ ne spivpadaŭt̆", "Pomilka", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			Storage.Encryption.Password = NewTextBox.Text;

			Close();
		}
	}
}
