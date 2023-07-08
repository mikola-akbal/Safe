using System;
using System.Security.Cryptography;
using System.Windows.Forms;




namespace Сейф.Формы
{
	public
	partial
	class
	Form_Открыть
	{
		private
		void
		Button_Открыть_Click(object sender, EventArgs e)
		{
			string
			Пароль =
			TextBox_Пароль.Text;




			Сущности.Данные
			Данные;

			try
			{
				Данные =
				Файл.Прочитать(Пароль);
			}
			catch (CryptographicException Криптографическое_Исключение)
			{
				Form_Сообщение.Показать
				(
					Текст:			Криптографическое_Исключение.Message + "\r\n\r\nНеправильный пароль?",
					Заголовок:		"Криптографическое исключение",
					Кнопки:			Кнопки.OK,
					Иконка:			Properties.Resources.Ошибка_50
				);




				TextBox_Пароль.Text = String.Empty;

				TextBox_Пароль.Focus();




				return;
			}




			Сейф.Данные.Неизменённые = Данные;

			Сейф.Данные.Изменяемые = Данные.Полная_Копия();

			Сейф.Пароль.Неизменённый = Пароль;

			Сейф.Пароль.Изменяемый = Пароль.Полная_Копия();




			Закрыть_Приложение_При_Закрытии_Формы = false;

			Close();




			var
			Form_Главная =
			new Form_Главная();




			Form_Главная.Show();
		}




		private
		void
		Button_Отмена_Click(object sender, EventArgs e)
		{
			Close();
		}




		private
		void
		Button_О_Программе_Click(object sender, EventArgs e)
		{
			var
			Form_О_Программе =
			new Формы.Form_О_Программе();




			Form_О_Программе.ShowDialog();
		}
	}
}
