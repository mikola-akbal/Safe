using System;
using System.Windows.Forms;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Изменение_Пароля
	{
		private
		void
		Button_Изменить_Click(object sender, EventArgs e)
		{
			if (TextBox_Текущий_Пароль.Text != Секреты.Пароль.Изменяемый)
			{
				MessageBox.Show
				(
					text:		"Неправильный текущий пароль",
					caption:	"Ошибка",
					buttons:	MessageBoxButtons.OK,
					icon:		MessageBoxIcon.Error
				);

				return;
			}




			if (TextBox_Подтверждение.Text != TextBox_Новый_Пароль.Text)
			{
				MessageBox.Show
				(
					text:		"Новый пароль и подтверждение не совпадают",
					caption:	"Ошибка",
					buttons:	MessageBoxButtons.OK,
					icon:		MessageBoxIcon.Error
				);

				return;
			}




			if (TextBox_Новый_Пароль.Text == Секреты.Пароль.Изменяемый)
			{
				MessageBox.Show
				(
					text:		"Новый пароль совпадает с текущим",
					caption:	"Ошибка",
					buttons:	MessageBoxButtons.OK,
					icon:		MessageBoxIcon.Error
				);

				return;
			}




			Секреты.Пароль.Изменяемый =
			Типы.Строка.Полная_Копия(TextBox_Новый_Пароль.Text);




			Close();




			MessageBox.Show
			(
				text:		"Пароль изменён!",
				caption:	"Информация",
				buttons:	MessageBoxButtons.OK,
				icon:		MessageBoxIcon.Information
			);
		}




		private
		void
		Button_Отмена_Click(object sender, EventArgs e)
		{
			Close();
		}
	}
}
