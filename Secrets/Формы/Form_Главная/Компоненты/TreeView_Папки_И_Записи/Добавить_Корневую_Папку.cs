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
				/// Добавляет в TreeView_Папки_И_Записи новую Корневую Папку
				/// </summary>
				public
				void
				Добавить_Корневую_Папку()
				{
					var
					Корневая_Папка =
					Секреты.Данные.Изменяемые.Добавить_Корневую_Папку();




					var
					TreeNode_Корневой_Папки =
					Добавить_TreeNode_Корневой_Папки(Корневая_Папка.Id);




					TreeNode_Корневой_Папки.Отобразить(Корневая_Папка);




					SelectedNode = TreeNode_Корневой_Папки;
				}
			}
		}
	}
}
