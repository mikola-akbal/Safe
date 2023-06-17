using System;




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
				/// Находит в TreeView_Папки_И_Записи TreeNode Папки и возвращает его.
				/// Ищет во всём дереве данных.
				/// Возвращает null, если TreeNode Папки с таким Id не найден.
				/// </summary>
				public
				TreeNode_Папка
				Найти_TreeNode_Папки(Guid Id_Папки)
				{
					var
					Корневые_TreeNode =
					Nodes;




					foreach (var Корневой_TreeNode in Корневые_TreeNode)
					{
						if (Корневой_TreeNode is TreeNode_Папка)
						{
							var
							TreeNode_Корневой_Папки =
							Корневой_TreeNode as TreeNode_Папка;




							if (TreeNode_Корневой_Папки.Id_Папки == Id_Папки)
							{
								return
								TreeNode_Корневой_Папки;
							}




							var
							TreeNode_Папки =
							TreeNode_Корневой_Папки.Найти_TreeNode_Папки(Id_Папки);




							if (TreeNode_Папки != null)
							{
								return
								TreeNode_Папки;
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
