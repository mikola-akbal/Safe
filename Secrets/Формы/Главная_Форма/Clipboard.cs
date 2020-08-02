using System;
using System.Windows.Forms;

namespace Секреты
{
	public partial class Главная_Форма
	{
		private void Кнопка_Скопировать_Логин_Click(object sender, EventArgs e)
		{
			Clipboard.SetText(Поле_Логина.Text);
		}

		private void Кнопка_Скопировать_Email_Click(object sender, EventArgs e)
		{
			Clipboard.SetText(Поле_Email.Text);
		}

		private void Кнопка_Скопировать_Пароль_Click(object sender, EventArgs e)
		{
			Clipboard.SetText(Поле_Пароля.Text);
		}

		private void Кнопка_Скопировать_Серийный_Номер_Click(object sender, EventArgs e)
		{
			Clipboard.SetText(Поле_Серийного_Номера.Text);
		}

		private void Кнопка_Скопировать_Телефон_Click(object sender, EventArgs e)
		{
			Clipboard.SetText(Поле_Телефона.Text);
		}

		private void Кнопка_Скопировать_URL_Click(object sender, EventArgs e)
		{
			Clipboard.SetText(Поле_URL.Text);
		}

		private void Кнопка_Скопировать_Информацию_Click(object sender, EventArgs e)
		{
			Clipboard.SetText(Поле_Информации.Text);
		}
	}
}
