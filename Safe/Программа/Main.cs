using Safe.Формы;
using Формы;




namespace Safe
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
			// To customize application configuration such as set high DPI settings or default font,
			// see https://aka.ms/applicationconfiguration.

			ApplicationConfiguration.Initialize();




			Application.SetDefaultFont(Шрифт.Стандартный);




			Миграция_8_В_9.Выполнить();




			if (Файл.Существует == false)
			{
				Файл.Создать();
			}




			var
			Form_Открыть =
			new Form_Открыть();




			Form_Открыть.Show();




			Task.Run(Лицензия.Определить_Действительность_В_Фоновом_Потоке);




			Application.Run();
		}
	}
}
