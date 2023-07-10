using System;




namespace Safe.Формы
{
	public
	partial
	class
	Form_Выбор_Папки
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
			TreeNode_Папка
			{
				/// <summary>
				/// Подсветка TreeNode Папки.
				/// Проходит по всему дереву Папки.
				/// </summary>
				public
				void
				Подсветка()
				{
					if (TreeView.SelectedNode == this)
					{
						if (ForeColor != Safe.Цвета.TreeNode.Выбранный.Текст)
						{
							ForeColor = Safe.Цвета.TreeNode.Выбранный.Текст;
						}

						if (BackColor != Safe.Цвета.TreeNode.Выбранный.Фон)
						{
							BackColor = Safe.Цвета.TreeNode.Выбранный.Фон;
						}
					}
					else
					{
						if (ForeColor != Safe.Цвета.TreeNode.Невыбранный.Текст)
						{
							ForeColor = Safe.Цвета.TreeNode.Невыбранный.Текст;
						}

						if (BackColor != Safe.Цвета.TreeNode.Невыбранный.Фон)
						{
							BackColor = Safe.Цвета.TreeNode.Невыбранный.Фон;
						}
					}




					foreach (var TreeNode in Nodes)
					{
						if (TreeNode is TreeNode_Папка)
						{
							var
							TreeNode_Папки =
							TreeNode as TreeNode_Папка;




							TreeNode_Папки.Подсветка();
						}
						else
						{
							throw
							new
							Exception($"TreeNode может быть объектом класса TreeNode_Папка, ничем иным. Тип объекта = {TreeNode.GetType().FullName}.");
						}
					}
				}
			}
		}
	}
}
