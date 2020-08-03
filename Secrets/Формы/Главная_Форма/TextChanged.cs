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




			var Выбранная_Запись = this.Выбранная_Запись();

			if (Выбранная_Запись == null)
			{
				return;
			}




			string Текст = Поле_Имени.Text;

			if (string.IsNullOrWhiteSpace(Текст))
			{
				Текст = null;
			}

			Выбранная_Запись.Имя = Текст;




			Подсветка_Поля_Имени();

			Подсветка_Записи(Выбранная_Запись);

			var Группа = Группа_Записи(Выбранная_Запись);

			Подсветка_Группы(Группа);
		}

		private void Поле_Логина_TextChanged(object sender, EventArgs e)
		{
			if (Выведение_Полей)
			{
				return;
			}




			var Выбранная_Запись = this.Выбранная_Запись();

			if (Выбранная_Запись == null)
			{
				return;
			}




			string Текст = Поле_Логина.Text;

			if (string.IsNullOrWhiteSpace(Текст))
			{
				Текст = null;
			}

			Выбранная_Запись.Логин = Текст;




			Подсветка_Поля_Логина();

			Подсветка_Записи(Выбранная_Запись);

			var Группа = Группа_Записи(Выбранная_Запись);

			Подсветка_Группы(Группа);
		}

		private void Поле_Email_TextChanged(object sender, EventArgs e)
		{
			if (Выведение_Полей)
			{
				return;
			}




			var Выбранная_Запись = this.Выбранная_Запись();

			if (Выбранная_Запись == null)
			{
				return;
			}




			string Текст = Поле_Email.Text;

			if (string.IsNullOrWhiteSpace(Текст))
			{
				Текст = null;
			}

			Выбранная_Запись.Email = Текст;




			Подсветка_Поля_Email();

			Подсветка_Записи(Выбранная_Запись);

			var Группа = Группа_Записи(Выбранная_Запись);

			Подсветка_Группы(Группа);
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




			var Выбранная_Запись = this.Выбранная_Запись();

			if (Выбранная_Запись == null)
			{
				return;
			}




			string Текст = Поле_Пароля.Text;

			if (string.IsNullOrWhiteSpace(Текст))
			{
				Текст = null;
			}

			Выбранная_Запись.Пароль = Текст;




			Подсветка_Поля_Пароля();

			Подсветка_Записи(Выбранная_Запись);

			var Группа = Группа_Записи(Выбранная_Запись);

			Подсветка_Группы(Группа);
		}

		private void Поле_Телефона_TextChanged(object sender, EventArgs e)
		{
			if (Выведение_Полей)
			{
				return;
			}




			var Выбранная_Запись = this.Выбранная_Запись();

			if (Выбранная_Запись == null)
			{
				return;
			}




			string Текст = Поле_Телефона.Text;

			if (string.IsNullOrWhiteSpace(Текст))
			{
				Текст = null;
			}

			Выбранная_Запись.Телефон = Текст;




			Подсветка_Поля_Телефона();

			Подсветка_Записи(Выбранная_Запись);

			var Группа = Группа_Записи(Выбранная_Запись);

			Подсветка_Группы(Группа);
		}

		private void Поле_Серийного_Номера_TextChanged(object sender, EventArgs e)
		{
			if (Выведение_Полей)
			{
				return;
			}




			var Выбранная_Запись = this.Выбранная_Запись();

			if (Выбранная_Запись == null)
			{
				return;
			}




			string Текст = Поле_Серийного_Номера.Text;

			if (string.IsNullOrWhiteSpace(Текст))
			{
				Текст = null;
			}

			Выбранная_Запись.Серийный_Номер = Текст;




			Подсветка_Поля_Серийного_Номера();

			Подсветка_Записи(Выбранная_Запись);

			var Группа = Группа_Записи(Выбранная_Запись);

			Подсветка_Группы(Группа);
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




			var Выбранная_Запись = this.Выбранная_Запись();

			if (Выбранная_Запись == null)
			{
				return;
			}




			string Текст = Поле_URL.Text;

			if (string.IsNullOrWhiteSpace(Текст))
			{
				Текст = null;
			}

			Выбранная_Запись.URL = Текст;




			Подсветка_Поля_URL();

			Подсветка_Записи(Выбранная_Запись);

			var Группа = Группа_Записи(Выбранная_Запись);

			Подсветка_Группы(Группа);
		}

		private void Поле_Информации_TextChanged(object sender, EventArgs e)
		{
			if (Выведение_Полей)
			{
				return;
			}




			var Выбранная_Запись = this.Выбранная_Запись();

			if (Выбранная_Запись == null)
			{
				return;
			}




			string Текст = Поле_Информации.Text;

			if (string.IsNullOrWhiteSpace(Текст))
			{
				Текст = null;
			}

			Выбранная_Запись.Информация = Текст;




			Подсветка_Поля_Информации();

			Подсветка_Записи(Выбранная_Запись);

			var Группа = Группа_Записи(Выбранная_Запись);

			Подсветка_Группы(Группа);
		}
	}
}
