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
			TreeNode_Файловый_Секрет
			{
				public
				void
				Отобразить()
				{
					var
					Файловый_Секрет =
					Сейф.Данные.Изменяемые.Найти_Файловый_Секрет(Id_Файлового_Секрета);




					if (Файловый_Секрет == null)
					{
						throw
						new
						Exception($"Файловый_Секрет == null - так быть не должно. Id_Файлового_Секрета = {Id_Файлового_Секрета}.");
					}




					string
					Фильтр =
					Form_Главная.Фильтр();




					if (Фильтр == null)
					{
						return;
					}




					if (Файловый_Секрет.Соответствует_Фильтру(Фильтр) == false)
					{
						Remove();

						return;
					}




					if (Text != Файловый_Секрет.Имя)
					{
						Text = Файловый_Секрет.Имя.Полная_Копия();
					}
				}
			}
		}
	}
}
