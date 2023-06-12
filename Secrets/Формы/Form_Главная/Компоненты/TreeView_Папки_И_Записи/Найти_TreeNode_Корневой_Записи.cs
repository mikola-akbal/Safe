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
				/// Находит в TreeView_Папки_И_Записи TreeNode Корневой Записи и возвращает его.
				/// Возвращает null, если TreeNode Корневой Записи с таким Id не найден.
				/// </summary>
				private
				TreeNode_Запись
				Найти_TreeNode_Корневой_Записи(Guid Id_Корневой_Записи)
				{
					var
					Корневые_TreeNode =
					Nodes;




					foreach (var Корневой_TreeNode in Корневые_TreeNode)
					{
						if (Корневой_TreeNode is TreeNode_Запись)
						{
							var
							TreeNode_Корневой_Записи =
							Корневой_TreeNode as TreeNode_Запись;




							if (TreeNode_Корневой_Записи.Id_Записи == Id_Корневой_Записи)
							{
								return
								TreeNode_Корневой_Записи;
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
