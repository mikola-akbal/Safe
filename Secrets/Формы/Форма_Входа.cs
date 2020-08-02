using System;
using System.Security.Cryptography;
using System.Windows.Forms;

namespace Секреты
{
	public partial class Форма_Входа : Form
	{
		private bool Закрыть_Приложение_При_Закрытии_Формы = true;

		public Форма_Входа()
		{
			InitializeComponent();
		}

		private void Кнопка_Закрыть_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void Форма_Входа_FormClosed(object sender, FormClosedEventArgs e)
		{
			if (Закрыть_Приложение_При_Закрытии_Формы)
			{
				Application.Exit();
			}
		}

		private void Кнопка_Войти_Click(object sender, EventArgs e)
		{
			Шифрование.Пароль = Поле_Пароля.Text;

			Данные Данные;

			try
			{
				Данные = Файл.Прочитать();
			}
			catch (CryptographicException Криптографическое_Исключение)
			{
				MessageBox.Show(Криптографическое_Исключение.Message, "Криптографическое исключение", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}




			Состояние.Неизменённые_Данные = Данные;

			var Json_Строка = Данные.Получить_В_Виде_Json_Строки();

			Состояние.Изменяемые_Данные = new Данные();

			Состояние.Изменяемые_Данные.Установить_Из_Json_Строки(Json_Строка);




			Закрыть_Приложение_При_Закрытии_Формы = false;

			Close();

			var Главная_Форма = new Главная_Форма();
			Главная_Форма.Show();
		}
	}
}
