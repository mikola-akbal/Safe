using Секреты.Сущности;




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
			TreeView_Папки_И_Записи
			{
				/// <summary>
				/// Добавляет Корневую Папку в TreeView_Папки_И_Записи
				/// </summary>
				public
				void
				Добавить_Корневую_Папку(Папка Корневая_Папка)
				{
					var
					TreeNode_Корневой_Папки =
					Добавить_TreeNode_Корневой_Папки(Корневая_Папка.Id);




					TreeNode_Корневой_Папки.Отобразить(Корневая_Папка);
				}
			}
		}
	}
}
