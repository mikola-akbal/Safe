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
			TreeNode_Строковый_Секрет
			{
				public
				void
				Отобразить()
				{
					var
					Строковый_Секрет =
					Сейф.Данные.Изменяемые.Найти_Строковый_Секрет(Id_Строкового_Секрета);




					if (Строковый_Секрет == null)
					{
						throw
						new
						Exception($"Строковый_Секрет == null - так быть не должно. Id_Строкового_Секрета = {Id_Строкового_Секрета}.");
					}




					string
					Фильтр =
					Form_Главная.Фильтр();




					if (Фильтр == null)
					{
						return;
					}




					if (Строковый_Секрет.Соответствует_Фильтру(Фильтр) == false)
					{
						Remove();

						return;
					}




					if (Text != Строковый_Секрет.Имя)
					{
						Text = Строковый_Секрет.Имя.Полная_Копия();
					}
				}
			}
		}
	}
}
