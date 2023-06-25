using System;




namespace Секреты.Формы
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
				TreeNode_Файловый_Секрет(Guid Id_Файлового_Секрета)
				{
					this.Id_Файлового_Секрета = Id_Файлового_Секрета;




					ImageKey = "Файловый_Секрет";

					SelectedImageKey = "Файловый_Секрет";

					StateImageKey = "Файловый_Секрет";




					Отобразить();

					Установить_Контекстное_Меню();
				}
			}
		}
	}
}
