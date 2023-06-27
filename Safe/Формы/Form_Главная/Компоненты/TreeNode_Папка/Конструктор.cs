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
			TreeNode_Папка
			{
				public
				TreeNode_Папка(Guid Id_Папки)
				{
					this.Id_Папки = Id_Папки;




					ImageKey = "Папка";

					SelectedImageKey = "Папка";

					StateImageKey = "Папка";




					Отобразить();

					Установить_Контекстное_Меню();
				}
			}
		}
	}
}
