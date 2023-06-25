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
			TreeView_Файловые_Секреты
			{
				/// <summary>
				/// Находит в TreeView_Файловые_Секреты TreeNode Файлового Секрета и возвращает его.
				/// Возвращает null, если TreeNode Файлового Секрета с таким Id не найден.
				/// TreeView_Файловые_Секреты имеет TreeNode только верхнего уровня.
				/// </summary>
				private
				TreeNode_Файловый_Секрет
				Найти_TreeNode_Файлового_Секрета(Guid Id_Файлового_Секрета)
				{
					foreach (var TreeNode in Nodes)
					{
						if (TreeNode is TreeNode_Файловый_Секрет)
						{
							var
							TreeNode_Файлового_Секрета =
							TreeNode as TreeNode_Файловый_Секрет;




							if (TreeNode_Файлового_Секрета.Id_Файлового_Секрета == Id_Файлового_Секрета)
							{
								return
								TreeNode_Файлового_Секрета;
							}
						}
						else
						{
							throw
							new
							Exception($"TreeNode может быть объектом класса TreeNode_Файловый_Секрет, ничем иным. Тип узла = {TreeNode.GetType().FullName}.");
						}
					}




					return
					null;
				}
			}
		}
	}
}
