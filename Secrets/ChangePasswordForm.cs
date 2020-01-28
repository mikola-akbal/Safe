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
				MessageBox.Show("Текущий пароль не совпадает", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			if (ConfirmTextBox.Text != NewTextBox.Text)
			{
				MessageBox.Show("Подтверждение не совпадает с новым паролем", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			Storage.Encryption.Password = NewTextBox.Text;

			Close();
		}
	}
}
