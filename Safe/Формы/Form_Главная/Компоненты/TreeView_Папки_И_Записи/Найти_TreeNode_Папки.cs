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
			TreeView_Папки_И_Записи
			{
				/// <summary>
				/// Находит в TreeView_Папки_И_Записи TreeNode Папки и возвращает его.
				/// Ищет во всём дереве данных.
				/// Возвращает null, если TreeNode Папки с таким Id не найден.
				/// </summary>
				public
				TreeNode_Папка
				Найти_TreeNode_Папки(Guid Id_Папки)
				{
					foreach (var TreeNode in Nodes)
					{
						if (TreeNode is TreeNode_Папка)
						{
							var
							TreeNode_Папки =
							TreeNode as TreeNode_Папка;




							if (TreeNode_Папки.Id_Папки == Id_Папки)
							{
								return
								TreeNode_Папки;
							}




							var
							TreeNode_Вложенной_Папки =
							TreeNode_Папки.Найти_TreeNode_Папки(Id_Папки);




							if (TreeNode_Вложенной_Папки != null)
							{
								return
								TreeNode_Вложенной_Папки;
							}
						}
					}




					return
					null;
				}
			}
		}
	}
}
