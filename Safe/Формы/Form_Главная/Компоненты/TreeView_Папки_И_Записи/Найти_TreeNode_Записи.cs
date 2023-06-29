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
					foreach (var TreeNode in Nodes)
					{
						if (TreeNode is TreeNode_Папка)
						{
							var
							TreeNode_Папки =
							TreeNode as TreeNode_Папка;




							var
							TreeNode_Записи =
							TreeNode_Папки.Найти_TreeNode_Записи(Id_Записи);




							if (TreeNode_Записи != null)
							{
								return
								TreeNode_Записи;
							}
						}
						else if (TreeNode is TreeNode_Запись)
						{
							var
							TreeNode_Записи =
							TreeNode as TreeNode_Запись;




							if (TreeNode_Записи.Id_Записи == Id_Записи)
							{
								return
								TreeNode_Записи;
							}
						}
						else
						{
							throw
							new
							Exception($"TreeNode может быть объектом класса TreeNode_Папка или TreeNode_Запись, ничем иным. Тип объекта = {TreeNode.GetType().FullName}.");
						}
					}




					return
					null;
				}
			}
		}
	}
}
