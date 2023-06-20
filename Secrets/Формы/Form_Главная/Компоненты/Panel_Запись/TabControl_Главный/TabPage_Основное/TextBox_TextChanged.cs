using System;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Главная
	{
		private
		partial
		class
		Компоненты
		{
			public
			partial
			class
			Panel_Запись
			{
				private
				partial
				class
				TabControl_Главный
				{
					private
					partial
					class
					TabPage_Основное
					{
						private
						void
						TextBox_Имя_TextChanged(object sender, EventArgs e)
						{
							var
							Запись =
							Секреты.Данные.Изменяемые.Найти_Запись(Id_Записи);




							if (Запись == null)
							{
								throw
								new
								Exception($"Запись == null - так быть не должно. Id_Записи = {Id_Записи}.");
							}




							Запись.Имя = Типы.Строка.Полная_Копия(TextBox_Имя.Text);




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
							Запись =
							Секреты.Данные.Изменяемые.Найти_Запись(Id_Записи);




							if (Запись == null)
							{
								throw
								new
								Exception($"Запись == null - так быть не должно. Id_Записи = {Id_Записи}.");
							}




							Запись.Комментарий = Типы.Строка.Полная_Копия(TextBox_Комментарий.Text);
						}
					}
				}
			}
		}
	}
}
