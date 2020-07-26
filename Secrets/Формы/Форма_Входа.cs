using System;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace Secrets
{
	public partial class Форма_Входа : Form
	{
		public Форма_Входа()
		{
			InitializeComponent();
		}

		private void CloseButton_Click(object sender, EventArgs e)
		{
			Application.Exit();
		}

		private void Форма_Входа_FormClosed(object sender, FormClosedEventArgs e)
		{
			Application.Exit();
		}

		private void EnterButton_Click(object sender, EventArgs e)
		{
			Шифрование.Установить_Пароль(PasswordTextBox.Text);

			try
			{
				Файл.Открыть();
			}
			catch (CryptographicException CryptographicException)
			{
				MessageBox.Show(CryptographicException.Message, "Криптографическое исключение", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			Hide();

			var Главная_Форма = new Главная_Форма();
			Главная_Форма.Show();
		}
	}
}
