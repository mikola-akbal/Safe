using System;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Выбор_Папки
	{
		private
		partial
		class
		Компоненты
		{
			public
			partial
			class
			TreeView_Папки
			{
				/// <summary>
				/// Находит в TreeView_Папки TreeNode Корневой Папки и возвращает его.
				/// Возвращает null, если TreeNode Корневой Папки с таким Id не найден.
				/// </summary>
				private
				TreeNode_Папка
				Найти_TreeNode_Корневой_Папки(Guid Id_Корневой_Папки)
				{
					var
					Корневые_TreeNode =
					TreeNode_Корень.Nodes;




					foreach (var Корневой_TreeNode in Корневые_TreeNode)
					{
						if (Корневой_TreeNode is TreeNode_Папка)
						{
							var
							TreeNode_Корневой_Папки =
							Корневой_TreeNode as TreeNode_Папка;




							if (TreeNode_Корневой_Папки.Id_Папки == Id_Корневой_Папки)
							{
								return
								TreeNode_Корневой_Папки;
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
