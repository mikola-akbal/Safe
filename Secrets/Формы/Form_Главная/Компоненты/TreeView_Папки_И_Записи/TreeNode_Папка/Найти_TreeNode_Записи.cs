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
				public
				partial
				class
				TreeNode_Папка
				{
					/// <summary>
					/// Находит в TreeNode Папки TreeNode Записи и возвращает его.
					/// Ищёт во всём дереве папки.
					/// Возвращает null, если TreeNode Записи с таким Id не найден.
					/// </summary>
					public
					TreeNode_Запись
					Найти_TreeNode_Записи(Guid Id_Записи)
					{
						foreach (var Вложенный_TreeNode in Вложенные_TreeNode)
						{
							if (Вложенный_TreeNode is TreeNode_Папка)
							{
								var
								TreeNode_Вложенной_Папки =
								Вложенный_TreeNode as TreeNode_Папка;




								var
								TreeNode_Записи =
								TreeNode_Вложенной_Папки.Найти_TreeNode_Записи(Id_Записи);




								if (TreeNode_Записи != null)
								{
									return
									TreeNode_Записи;
								}
							}
							else if (Вложенный_TreeNode is TreeNode_Запись)
							{
								var
								TreeNode_Вложенной_Записи =
								Вложенный_TreeNode as TreeNode_Запись;




								if (TreeNode_Вложенной_Записи.Id_Записи == Id_Записи)
								{
									return
									TreeNode_Вложенной_Записи;
								}
							}
							else
							{
								throw
								new
								Exception($"Вложенный_TreeNode может быть объектом класса TreeNode_Папка или TreeNode_Запись, ничем иным. Тип объекта = {Вложенный_TreeNode.GetType().FullName}.");
							}
						}




						return
						null;
					}
				}
			}
		}
	}
}
