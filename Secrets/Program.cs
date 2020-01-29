using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Secrets
{
	static class Program
	{
		/// <summary>
		/// Главная точка входа для приложения.
		/// </summary>
		[STAThread]
		static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);

			if (Storage.File.Exists())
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

				Storage.File.Create();

				var MainForm = new MainForm();
				MainForm.Show();
			}

			Application.Run();
		}
	}
}
