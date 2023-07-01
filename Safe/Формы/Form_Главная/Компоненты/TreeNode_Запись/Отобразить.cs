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
			TreeNode_Запись
			{
				public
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




					if (Запись.Соответствует_Фильтру(Form_Главная.Фильтр) == false)
					{
						Remove();

						return;
					}




					if (Text != Запись.Имя)
					{
						Text = Запись.Имя.Полная_Копия();
					}
				}
			}
		}
	}
}
