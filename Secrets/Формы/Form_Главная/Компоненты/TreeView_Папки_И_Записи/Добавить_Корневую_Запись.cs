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
				/// Добавляет в TreeView_Папки_И_Записи новую Корневую Запись
				/// </summary>
				public
				void
				Добавить_Корневую_Запись()
				{
					var
					Корневая_Запись =
					Секреты.Данные.Изменяемые.Добавить_Корневую_Запись();




					var
					TreeNode_Корневой_Записи =
					Добавить_TreeNode_Корневой_Записи(Корневая_Запись.Id);




					TreeNode_Корневой_Записи.Отобразить(Корневая_Запись);




					SelectedNode = TreeNode_Корневой_Записи;
				}
			}
		}
	}
}
