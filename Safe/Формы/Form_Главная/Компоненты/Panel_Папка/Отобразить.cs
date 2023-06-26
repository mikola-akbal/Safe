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
			Panel_Папка
			{
				private
				void
				Отобразить()
				{
					var
					Папка =
					Сейф.Данные.Изменяемые.Найти_Папку(Id_Папки);




					if (Папка == null)
					{
						throw
						new
						Exception($"Папка == null - так быть не должно");
					}




					TextBox_Имя.Text = Типы.Строка.Полная_Копия(Папка.Имя);

					TextBox_Комментарий.Text = Типы.Строка.Полная_Копия(Папка.Комментарий);
				}
			}
		}
	}
}
