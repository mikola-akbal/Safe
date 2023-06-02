using System;
using System.Windows.Forms;




namespace Секреты
{
	public
	partial
	class
	Главная_Форма
	{
		private void Кнопка_Скопировать_Логин_Click(object sender, EventArgs e)
		{
			string Текст = Поле_Логина.Text;

			if (Текст == null ||
				Текст == string.Empty)
			{
				Clipboard.Clear();

				return;
			}




			Clipboard.SetText(Текст);
		}




		private void Кнопка_Скопировать_Email_Click(object sender, EventArgs e)
		{
			string Текст = Поле_Email.Text;

			if (Текст == null ||
				Текст == string.Empty)
			{
				Clipboard.Clear();

				return;
			}




			Clipboard.SetText(Текст);
		}




		private void Кнопка_Скопировать_Пароль_Click(object sender, EventArgs e)
		{
			string Текст = Поле_Пароля.Text;

			if (Текст == null ||
				Текст == string.Empty)
			{
				Clipboard.Clear();

				return;
			}




			Clipboard.SetText(Текст);
		}




		private void Кнопка_Скопировать_Серийный_Номер_Click(object sender, EventArgs e)
		{
			string Текст = Поле_Серийного_Номера.Text;

			if (Текст == null ||
				Текст == string.Empty)
			{
				Clipboard.Clear();

				return;
			}




			Clipboard.SetText(Текст);
		}




		private void Кнопка_Скопировать_Телефон_Click(object sender, EventArgs e)
		{
			string Текст = Поле_Телефона.Text;

			if (Текст == null ||
				Текст == string.Empty)
			{
				Clipboard.Clear();

				return;
			}




			Clipboard.SetText(Текст);
		}




		private void Кнопка_Скопировать_URL_Click(object sender, EventArgs e)
		{
			string Текст = Поле_URL.Text;

			if (Текст == null ||
				Текст == string.Empty)
			{
				Clipboard.Clear();

				return;
			}




			Clipboard.SetText(Текст);
		}




		private void Кнопка_Скопировать_Информацию_Click(object sender, EventArgs e)
		{
			string Текст = Поле_Информации.Text;

			if (Текст == null ||
				Текст == string.Empty)
			{
				Clipboard.Clear();

				return;
			}




			Clipboard.SetText(Текст);
		}
	}
}
