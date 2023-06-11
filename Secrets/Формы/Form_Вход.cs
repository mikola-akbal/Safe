using System;
using System.Security.Cryptography;
using System.Windows.Forms;
using Секреты.Сущности;
using Секреты.Формы;




namespace Секреты.Формы
{
	public partial class Form_Вход : Form
	{
		private
		bool
		Закрыть_Приложение_При_Закрытии_Формы = true;




		public
		Form_Вход()
		{
			InitializeComponent();

			Icon = Properties.Resources.Иконка_Приложения;
		}




		private void Button_Отмена_Click(object sender, EventArgs e)
		{
			Close();
		}




		private void Form_Вход_FormClosed(object sender, FormClosedEventArgs e)
		{
			if (Закрыть_Приложение_При_Закрытии_Формы)
			{
				Application.Exit();
			}
		}




		private void Button_Войти_Click(object sender, EventArgs e)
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
	}
}
