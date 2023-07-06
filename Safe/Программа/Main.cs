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
				Журнал.Исключение(Исключение);
			}
		}
	}
}
