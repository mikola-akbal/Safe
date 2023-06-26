using System;




namespace Сейф.Формы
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
				private
				void
				TextBox_Имя_TextChanged(object sender, EventArgs e)
				{
					if (Отображение)
					{
						return;
					}




					var
					Файловый_Секрет =
					Сейф.Данные.Изменяемые.Найти_Файловый_Секрет(Id_Файлового_Секрета);




					if (Файловый_Секрет == null)
					{
						throw
						new
						Exception($"Файловый_Секрет == null - так быть не должно. Id_Файлового_Секрета = {Id_Файлового_Секрета}.");
					}




					Файловый_Секрет.Имя = TextBox_Имя.Text.Полная_Копия();




					Компоненты.TreeView_Файловые_Секреты.Найти()?.Отобразить();
				}




				private
				void
				TextBox_Имя_Файла_TextChanged(object sender, EventArgs e)
				{
					if (Отображение)
					{
						return;
					}




					var
					Файловый_Секрет =
					Сейф.Данные.Изменяемые.Найти_Файловый_Секрет(Id_Файлового_Секрета);




					if (Файловый_Секрет == null)
					{
						throw
						new
						Exception($"Файловый_Секрет == null - так быть не должно. Id_Файлового_Секрета = {Id_Файлового_Секрета}.");
					}




					Файловый_Секрет.Имя_Файла = TextBox_Имя_Файла.Text.Полная_Копия();
				}




				private
				void
				TextBox_Комментарий_TextChanged(object sender, EventArgs e)
				{
					if (Отображение)
					{
						return;
					}




					var
					Файловый_Секрет =
					Сейф.Данные.Изменяемые.Найти_Файловый_Секрет(Id_Файлового_Секрета);




					if (Файловый_Секрет == null)
					{
						throw
						new
						Exception($"Файловый_Секрет == null - так быть не должно. Id_Файлового_Секрета = {Id_Файлового_Секрета}.");
					}




					Файловый_Секрет.Комментарий = TextBox_Комментарий.Text.Полная_Копия();
				}
			}
		}
	}
}
