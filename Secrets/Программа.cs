using System;
using System.IO;
using System.Windows.Forms;

namespace Secrets
{
	static class Программа
	{
		/// <summary>
		/// Главная точка входа для приложения
		/// </summary>
		[STAThread]
		static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);

			if (Файл.Существует())
			{
				var Форма_Входа = new Форма_Входа();
				Форма_Входа.Show();
			}
			else
			{
				var Answer = MessageBox.Show("Файл-хранилище не существует. Создать пустое хранилище с пустым паролем?", "Вопрос", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

				if (Answer != DialogResult.Yes)
				{
					return;
				}

				Файл.Создать();

				var Главная_Форма = new Главная_Форма();
				Главная_Форма.Show();
			}

			Application.Run();
		}

		/// <summary>
		/// Возвращает папку исполнимого файла (без слэша на конце)
		/// </summary>
		public static string ExecutableDirectory
		{
			get
			{
				return Path.GetDirectoryName(Application.ExecutablePath);
			}
		}
	}
}
