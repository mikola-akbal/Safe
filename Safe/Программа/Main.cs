using Утилиты;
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
			try
			{
				// To customize application configuration such as set high DPI settings or default font,
				// see https://aka.ms/applicationconfiguration.

				ApplicationConfiguration.Initialize();




				Миграция_5_В_8.Выполнить();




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




				Form_Сообщение.Показать
				(
					Текст:			Исключение.Message,
					Заголовок:		"Исключение",
					Кнопки:			Кнопки.OK,
					Иконка:			Properties.Resources.Ошибка_50
				);
			}
		}
	}
}
