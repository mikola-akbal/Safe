using System;

namespace Секреты
{
	public partial class Главная_Форма
	{
		private void Поле_Имени_TextChanged(object sender, EventArgs e)
		{
			if (Выведение_Полей)
			{
				return;
			}

			var выбранная_Запись = Выбранная_Запись();

			if (выбранная_Запись == null)
			{
				return;
			}

			выбранная_Запись.Имя = Поле_Имени.Text;

			Подсветка_Поля_Имени();

			Подсветка_Записи(выбранная_Запись);
		}

		private void Поле_Логина_TextChanged(object sender, EventArgs e)
		{
			if (Выведение_Полей)
			{
				return;
			}

			var выбранная_Запись = Выбранная_Запись();

			if (выбранная_Запись == null)
			{
				return;
			}

			выбранная_Запись.Логин = Поле_Логина.Text;

			Подсветка_Поля_Логина();

			Подсветка_Записи(выбранная_Запись);
		}

		private void Поле_Email_TextChanged(object sender, EventArgs e)
		{
			if (Выведение_Полей)
			{
				return;
			}

			var выбранная_Запись = Выбранная_Запись();

			if (выбранная_Запись == null)
			{
				return;
			}

			выбранная_Запись.Email = Поле_Email.Text;

			Подсветка_Поля_Email();

			Подсветка_Записи(выбранная_Запись);
		}

		private void Поле_Пароля_TextChanged(object sender, EventArgs e)
		{
			if (Поле_Длины_Пароля.Enabled)
			{
				Поле_Длины_Пароля.Text = Поле_Пароля.Text.Length.ToString();
			}

			if (Выведение_Полей)
			{
				return;
			}

			var выбранная_Запись = Выбранная_Запись();

			if (выбранная_Запись == null)
			{
				return;
			}

			выбранная_Запись.Пароль = Поле_Пароля.Text;

			Подсветка_Поля_Пароля();

			Подсветка_Записи(выбранная_Запись);
		}

		private void Поле_Телефона_TextChanged(object sender, EventArgs e)
		{
			if (Выведение_Полей)
			{
				return;
			}

			var выбранная_Запись = Выбранная_Запись();

			if (выбранная_Запись == null)
			{
				return;
			}

			выбранная_Запись.Телефон = Поле_Телефона.Text;

			Подсветка_Поля_Телефона();

			Подсветка_Записи(выбранная_Запись);
		}

		private void Поле_Серийного_Номера_TextChanged(object sender, EventArgs e)
		{
			if (Выведение_Полей)
			{
				return;
			}

			var выбранная_Запись = Выбранная_Запись();

			if (выбранная_Запись == null)
			{
				return;
			}

			выбранная_Запись.Серийный_Номер = Поле_Серийного_Номера.Text;

			Подсветка_Поля_Серийного_Номера();

			Подсветка_Записи(выбранная_Запись);
		}

		private void Поле_URL_TextChanged(object sender, EventArgs e)
		{
			if (Поле_URL.Text.Length > 0)
			{
				Ссылка_URL.Enabled = true;
			}
			else
			{
				Ссылка_URL.Enabled = false;
			}

			if (Выведение_Полей)
			{
				return;
			}

			var выбранная_Запись = Выбранная_Запись();

			if (выбранная_Запись == null)
			{
				return;
			}

			выбранная_Запись.URL = Поле_URL.Text;

			Подсветка_Поля_URL();

			Подсветка_Записи(выбранная_Запись);
		}

		private void Поле_Информации_TextChanged(object sender, EventArgs e)
		{
			if (Выведение_Полей)
			{
				return;
			}

			var выбранная_Запись = Выбранная_Запись();

			if (выбранная_Запись == null)
			{
				return;
			}

			выбранная_Запись.Информация = Поле_Информации.Text;

			Подсветка_Поля_Информации();

			Подсветка_Записи(выбранная_Запись);
		}
	}
}
