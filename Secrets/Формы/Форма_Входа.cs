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

			Icon = Properties.Resources.Иконка_Приложения;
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
			string Пароль = Поле_Пароля.Text;

Версия_1.Преобразовать_Версию_1_В_Версию_2.Выполнить(Пароль);

			Данные Данные;

			try
			{
				Данные = Файл.Прочитать(Пароль);
			}
			catch (CryptographicException Криптографическое_Исключение)
			{
				MessageBox.Show(Криптографическое_Исключение.Message, "Криптографическое исключение", MessageBoxButtons.OK, MessageBoxIcon.Error);
				return;
			}

			Закрыть_Приложение_При_Закрытии_Формы = false;

			Close();

			var Главная_Форма = new Главная_Форма(Данные, Пароль);
			Главная_Форма.Show();
		}
	}
}
