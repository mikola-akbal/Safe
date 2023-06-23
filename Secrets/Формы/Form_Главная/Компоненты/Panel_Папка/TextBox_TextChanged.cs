using System;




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
			Panel_Папка
			{
				private
				void
				TextBox_Имя_TextChanged(object sender, EventArgs e)
				{
					var
					Папка =
					Секреты.Данные.Изменяемые.Найти_Папку(Id_Папки);




					if (Папка == null)
					{
						throw
						new
						Exception($"Папка == null - так быть не должно. Id_Папки = {Id_Папки}.");
					}




					Папка.Имя = Типы.Строка.Полная_Копия(TextBox_Имя.Text);




					var
					TreeView_Папки_И_Записи =
					Form_Главная.Компоненты.TreeView_Папки_И_Записи.Найти();




					if (TreeView_Папки_И_Записи == null)
					{
						return;
					}




					TreeView_Папки_И_Записи.Отобразить();
				}




				private
				void
				TextBox_Комментарий_TextChanged(object sender, EventArgs e)
				{
					var
					Папка =
					Секреты.Данные.Изменяемые.Найти_Папку(Id_Папки);




					if (Папка == null)
					{
						throw
						new
						Exception($"Папка == null - так быть не должно. Id_Папки = {Id_Папки}.");
					}




					Папка.Комментарий = Типы.Строка.Полная_Копия(TextBox_Комментарий.Text);
				}
			}
		}
	}
}
