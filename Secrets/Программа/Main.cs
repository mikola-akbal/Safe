using System;
using System.Windows.Forms;

namespace Секреты
{
	public static partial class Программа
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
				var Ответ = MessageBox.Show("Файл секретов не существует. Создать пустой файл с пустым паролем?", "Вопрос", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

				if (Ответ != DialogResult.OK)
				{
					return;
				}

				Файл.Создать_Пустой_Файл_С_Пустым_Паролем();

				var Главная_Форма = new Главная_Форма();
				Главная_Форма.Show();
			}

			Application.Run();
		}
	}
}
