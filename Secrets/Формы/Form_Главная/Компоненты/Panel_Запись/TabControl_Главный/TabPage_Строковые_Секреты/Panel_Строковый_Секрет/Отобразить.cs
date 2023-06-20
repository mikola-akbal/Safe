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
					TabPage_Строковые_Секреты
					{
						private
						partial
						class
						Panel_Строковый_Секрет
						{
							public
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
									Exception($"Строковый_Секрет == null - так быть не должно. Id_Строкового_Секрета = {Id_Строкового_Секрета}.");
								}




								TextBox_Имя.Text = Типы.Строка.Полная_Копия(Строковый_Секрет.Имя);

								TextBox_Значение.Text = Типы.Строка.Полная_Копия(Строковый_Секрет.Значение);

								TextBox_Комментарий.Text = Типы.Строка.Полная_Копия(Строковый_Секрет.Комментарий);
							}
						}
					}
				}
			}
		}
	}
}
