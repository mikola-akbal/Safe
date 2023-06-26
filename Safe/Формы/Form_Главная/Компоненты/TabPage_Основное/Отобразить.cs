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
			TabPage_Основное
			{
				private
				void
				Отобразить()
				{
					var
					Запись =
					Сейф.Данные.Изменяемые.Найти_Запись(Id_Записи);




					if (Запись == null)
					{
						throw
						new
						Exception($"Запись == null - так быть не должно. Id_Записи = {Id_Записи}.");
					}




					TextBox_Имя.Text = Запись.Имя.Полная_Копия();

					TextBox_Комментарий.Text = Запись.Комментарий.Полная_Копия();
				}
			}
		}
	}
}
