using System;
using System.Security.Cryptography;
using System.Windows.Forms;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Вход
	{
		private
		void
		Button_Отмена_Click(object sender, EventArgs e)
		{
			Close();
		}




		private
		void
		Button_Войти_Click(object sender, EventArgs e)
		{
			string
			Пароль =
			TextBox_Пароль.Text;




			Сущности.Данные
			Данные;

			try
			{
				Данные =
				Хранилище.Прочитать(Пароль);
			}
			catch (CryptographicException Криптографическое_Исключение)
			{
				MessageBox.Show
				(
					text:		Криптографическое_Исключение.Message + "\r\n\r\nНеправильный пароль?",
					caption:	"Криптографическое исключение",
					buttons:	MessageBoxButtons.OK,
					icon:		MessageBoxIcon.Error
				);




				return;
			}




			Секреты.Данные.Неизменённые = Данные;

			Секреты.Данные.Изменяемые = Данные.Полная_Копия();

			Секреты.Пароль.Неизменённый = Пароль;

			Секреты.Пароль.Изменяемый = Типы.Строка.Полная_Копия(Пароль);




			Закрыть_Приложение_При_Закрытии_Формы = false;

			Close();




			var
			Form_Главная =
			new Form_Главная();




			Form_Главная.Show();
		}




		private
		void
		Button_О_Программе_Click(object sender, EventArgs e)
		{
			var
			Form_О_Программе =
			new Секреты.Формы.Form_О_Программе();




			Form_О_Программе.ShowDialog();
		}
	}
}
