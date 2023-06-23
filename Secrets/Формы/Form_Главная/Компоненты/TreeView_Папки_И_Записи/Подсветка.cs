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
				/// Подсветка TreeView_Папки_И_Записи.
				/// Проходит по всему дереву Данных.
				/// </summary>
				private
				void
				Подсветка()
				{
					SuspendLayout();




					foreach (var Корневой_TreeNode in Корневые_TreeNode)
					{
						if (Корневой_TreeNode is TreeNode_Папка)
						{
							var
							Корневой_TreeNode_Папки =
							Корневой_TreeNode as TreeNode_Папка;




							Корневой_TreeNode_Папки.Подсветка();
						}
						else if (Корневой_TreeNode is TreeNode_Запись)
						{
							var
							Корневой_TreeNode_Записи =
							Корневой_TreeNode as TreeNode_Запись;




							Корневой_TreeNode_Записи.Подсветка();
						}
						else
						{
							throw
							new
							Exception($"Корневой_TreeNode может быть объектом класса TreeNode_Папка или TreeNode_Запись, ничем иным. Тип объекта = {Корневой_TreeNode.GetType().FullName}.");
						}
					}




					ResumeLayout();
				}
			}
		}
	}
}
