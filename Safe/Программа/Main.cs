using Safe.Формы;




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




			Form_Напоминание.Тест_Корректности();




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
	}
}
