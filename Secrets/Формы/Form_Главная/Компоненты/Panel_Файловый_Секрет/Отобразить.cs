using System;
using System.Windows.Forms;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Главная
	{
		public
		static
		partial
		class
		Компоненты
		{
			public
			partial
			class
			Panel_Файловый_Секрет
			{
				public
				void
				Отобразить()
				{
					var
					Файловый_Секрет =
					Секреты.Данные.Изменяемые.Найти_Файловый_Секрет(Id_Файлового_Секрета);




					if (Файловый_Секрет == null)
					{
						throw
						new
						Exception($"Файловый_Секрет == null - так быть не должно. Id_Файлового_Секрета = {Id_Файлового_Секрета}.");
					}




					TextBox_Имя.Text = Типы.Строка.Полная_Копия(Файловый_Секрет.Имя);

					TextBox_Имя_Файла.Text = Типы.Строка.Полная_Копия(Файловый_Секрет.Имя_Файла);

					TextBox_Комментарий.Text = Типы.Строка.Полная_Копия(Файловый_Секрет.Комментарий);
				}
			}
		}
	}
}
