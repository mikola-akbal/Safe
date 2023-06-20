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
					public
					partial
					class
					TabPage_Основное
					{
						private
						void
						Отобразить()
						{
							var
							Запись =
							Секреты.Данные.Изменяемые.Найти_Запись(Id_Записи);




							if (Запись == null)
							{
								throw
								new
								Exception($"Запись == null - так быть не должно");
							}




							TextBox_Имя.Text = Типы.Строка.Полная_Копия(Запись.Имя);

							TextBox_Комментарий.Text = Типы.Строка.Полная_Копия(Запись.Комментарий);
						}
					}
				}
			}
		}
	}
}
