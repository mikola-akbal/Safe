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
					TabPage_Строковые_Секреты
					{
						private
						partial
						class
						ListBox_Строковые_Секреты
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




								foreach (var Строковый_Секрет in Запись.Строковые_Секреты)
								{
									var
									Полная_Копия =
									Строковый_Секрет.Полная_Копия();




									Items.Add(Полная_Копия);
								}
							}
						}
					}
				}
			}
		}
	}
}
