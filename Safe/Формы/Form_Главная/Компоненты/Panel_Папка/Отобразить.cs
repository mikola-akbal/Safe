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
				public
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
						Exception($"Папка == null - так быть не должно. Id_Папки = {Id_Папки}.");
					}




					TextBox_Имя.Text = Папка.Имя.Полная_Копия();

					TextBox_Комментарий.Text = Папка.Комментарий.Полная_Копия();
				}
			}
		}
	}
}
