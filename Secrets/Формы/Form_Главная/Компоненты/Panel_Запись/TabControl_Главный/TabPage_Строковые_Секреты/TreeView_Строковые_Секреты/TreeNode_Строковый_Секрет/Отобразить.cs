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
						TreeView_Строковые_Секреты
						{
							private
							partial
							class
							TreeNode_Строковый_Секрет
							{
								private
								void
								Отобразить()
								{
									var
									Строковый_Секрет =
									Секреты.Данные.Изменяемые.Найти_Строковый_Секрет(Id_Строкового_Секрета);




									if (Строковый_Секрет == null)
									{
										throw
										new
										Exception($"Строковый_Секрет == null - так быть не должно");
									}




									Text = Типы.Строка.Полная_Копия(Строковый_Секрет.Имя);
								}
							}
						}
					}
				}
			}
		}
	}
}
