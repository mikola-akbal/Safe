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
			TreeView_Папки_И_Записи
			{
				/// <summary>
				/// Находит в TreeView_Папки_И_Записи TreeNode Записи и возвращает его.
				/// Ищет во всём дереве данных.
				/// Возвращает null, если TreeNode Записи с таким Id не найден.
				/// </summary>
				public
				TreeNode_Запись
				Найти_TreeNode_Записи(Guid Id_Записи)
				{
					foreach (var Корневой_TreeNode in Корневые_TreeNode)
					{
						if (Корневой_TreeNode is TreeNode_Папка)
						{
							var
							TreeNode_Корневой_Папки =
							Корневой_TreeNode as TreeNode_Папка;




							var
							TreeNode_Записи =
							TreeNode_Корневой_Папки.Найти_TreeNode_Записи(Id_Записи);




							if (TreeNode_Записи != null)
							{
								return
								TreeNode_Записи;
							}
						}
						else if (Корневой_TreeNode is TreeNode_Запись)
						{
							var
							TreeNode_Корневой_Записи =
							Корневой_TreeNode as TreeNode_Запись;




							if (TreeNode_Корневой_Записи.Id_Записи == Id_Записи)
							{
								return
								TreeNode_Корневой_Записи;
							}
						}
						else
						{
							throw
							new
							Exception($"Корневой_TreeNode может быть объектом класса TreeNode_Папка или TreeNode_Запись, ничем иным. Тип объекта = {Корневой_TreeNode.GetType().FullName}.");
						}
					}




					return
					null;
				}
			}
		}
	}
}
