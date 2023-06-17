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




					TextBox_Запись_Имя.Text = Запись.Имя;

					TextBox_Запись_Комментарий.Text = Запись.Комментарий;
				}
			}
		}
	}
}
