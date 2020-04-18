using System;
using System.IO;
using System.Windows.Forms;

namespace Secrets
{
	static class Program
	{
		/// <summary>
		/// Главная точка входа для приложения
		/// </summary>
		[STAThread]
		static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);

			if (File.Exists())
			{
				var LoginForm = new LoginForm();
				LoginForm.Show();
			}
			else
			{
				var Answer = MessageBox.Show("Файл-хранилище не существует. Создать пустое хранилище с пустым паролем?", "Вопрос", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

				if (Answer != DialogResult.Yes)
				{
					return;
				}

				File.Create();

				var MainForm = new MainForm();
				MainForm.Show();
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
