using System;
using System.Windows.Forms;

namespace Секреты
{
	public partial class Форма_Изменения_Пароля : Form
	{
		public Форма_Изменения_Пароля()
		{
			InitializeComponent();

			Icon = Properties.Resources.Иконка_Приложения;
		}

		private void Кнопка_Закрыть_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void ChangeButton_Click(object sender, EventArgs e)
		{
			if (Шифрование.Пароль != PreviousTextBox.Text)
			{
				MessageBox.Show("Текущий пароль не совпадает", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			if (ConfirmTextBox.Text != NewTextBox.Text)
			{
				MessageBox.Show("Подтверждение не совпадает с новым паролем", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			Шифрование.Изменить_Пароль(NewTextBox.Text);

			Close();
		}
	}
}
