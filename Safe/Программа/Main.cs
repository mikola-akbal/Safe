using System;
using System.Windows.Forms;
using Сейф.Формы;
using Утилиты;




namespace Сейф
{
	public
	static
	partial
	class
	Программа
	{
		/// <summary>
		/// Главная точка входа для приложения
		/// </summary>
		[STAThread]
		static
		void
		Main()
		{
			try
			{
				Application.EnableVisualStyles();

				Application.SetCompatibleTextRenderingDefault(false);




				if (Файл.Существует == false)
				{
					var
					Ответ =
					MessageBox.Show
					(
						text:		"Файл Сейфа не обнаружен. Создать пустой Файл Сейфа с пустым паролем?",
						caption:	"Вопрос",
						buttons:	MessageBoxButtons.OKCancel,
						icon:		MessageBoxIcon.Question
					);




					if (Ответ != DialogResult.OK)
					{
						return;
					}




					Файл.Создать();
				}




				var
				Form_Открыть =
				new Form_Открыть();




				Form_Открыть.Show();




				Application.Run();
			}
			catch (Exception Исключение)
			{
				Отладка.Исключение
				(
					Префикс:		"Исключение в Main()",
					Исключение:		Исключение
				);
			}
		}
	}
}
