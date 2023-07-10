using System;




namespace Safe.Формы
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
				TreeNode_Запись(Guid Id_Записи)
				{
					this.Id_Записи = Id_Записи;




					ImageKey = "Запись";

					SelectedImageKey = "Запись";

					StateImageKey = "Запись";




					Отобразить();

					Установить_Контекстное_Меню();
				}
			}
		}
	}
}
