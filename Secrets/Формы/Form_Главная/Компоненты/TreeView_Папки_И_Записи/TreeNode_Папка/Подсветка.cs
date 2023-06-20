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
					/// Подсветка TreeNode Папки.
					/// Проходит по всему дереву Папки.
					/// </summary>
					public
					void
					Подсветка()
					{
						if (TreeView_Папки_И_Записи.SelectedNode == this)
						{
							if (ForeColor != Секреты.Цвета.TreeNode.Выбранный.Текст)
							{
								ForeColor = Секреты.Цвета.TreeNode.Выбранный.Текст;
							}

							if (BackColor != Секреты.Цвета.TreeNode.Выбранный.Фон)
							{
								BackColor = Секреты.Цвета.TreeNode.Выбранный.Фон;
							}
						}
						else
						{
							if (ForeColor != Секреты.Цвета.TreeNode.Невыбранный.Текст)
							{
								ForeColor = Секреты.Цвета.TreeNode.Невыбранный.Текст;
							}

							if (BackColor != Секреты.Цвета.TreeNode.Невыбранный.Фон)
							{
								BackColor = Секреты.Цвета.TreeNode.Невыбранный.Фон;
							}
						}




						foreach (var Вложенный_TreeNode in Вложенные_TreeNode)
						{
							if (Вложенный_TreeNode is TreeNode_Папка)
							{
								var
								Вложенный_TreeNode_Папки =
								Вложенный_TreeNode as TreeNode_Папка;




								Вложенный_TreeNode_Папки.Подсветка();
							}
							else if (Вложенный_TreeNode is TreeNode_Запись)
							{
								var
								Вложенный_TreeNode_Записи =
								Вложенный_TreeNode as TreeNode_Запись;




								Вложенный_TreeNode_Записи.Подсветка();
							}
							else
							{
								throw
								new
								Exception($"Вложенный_TreeNode может быть объектом класса TreeNode_Папка или TreeNode_Запись, ничем иным. Тип объекта = {Вложенный_TreeNode.GetType().FullName}.");
							}
						}
					}
				}
			}
		}
	}
}
