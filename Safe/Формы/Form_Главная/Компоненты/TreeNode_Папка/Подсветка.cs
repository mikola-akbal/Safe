namespace Safe.Формы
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
					bool
					Имя_Папки_Изменено =
					Safe.Изменённость.Папка.Имя(Id_Папки);




					if (Имя_Папки_Изменено)
					{
						if (TreeView_Папки_И_Записи.SelectedNode == this)
						{
							if (ForeColor != Safe.Цвета.Текст.Изменённый.Выделенный.Шрифт)
							{
								ForeColor = Safe.Цвета.Текст.Изменённый.Выделенный.Шрифт;
							}

							if (BackColor != Safe.Цвета.Текст.Изменённый.Выделенный.Фон)
							{
								BackColor = Safe.Цвета.Текст.Изменённый.Выделенный.Фон;
							}
						}
						else
						{
							if (ForeColor != Safe.Цвета.Текст.Изменённый.Невыделенный.Шрифт)
							{
								ForeColor = Safe.Цвета.Текст.Изменённый.Невыделенный.Шрифт;
							}

							if (BackColor != Safe.Цвета.Текст.Изменённый.Невыделенный.Фон)
							{
								BackColor = Safe.Цвета.Текст.Изменённый.Невыделенный.Фон;
							}
						}
					}
					else
					{
						if (TreeView_Папки_И_Записи.SelectedNode == this)
						{
							if (ForeColor != Safe.Цвета.Текст.Неизменённый.Выделенный.Шрифт)
							{
								ForeColor = Safe.Цвета.Текст.Неизменённый.Выделенный.Шрифт;
							}

							if (BackColor != Safe.Цвета.Текст.Неизменённый.Выделенный.Фон)
							{
								BackColor = Safe.Цвета.Текст.Неизменённый.Выделенный.Фон;
							}
						}
						else
						{
							if (ForeColor != Safe.Цвета.Текст.Неизменённый.Невыделенный.Шрифт)
							{
								ForeColor = Safe.Цвета.Текст.Неизменённый.Невыделенный.Шрифт;
							}

							if (BackColor != Safe.Цвета.Текст.Неизменённый.Невыделенный.Фон)
							{
								BackColor = Safe.Цвета.Текст.Неизменённый.Невыделенный.Фон;
							}
						}
					}




					foreach (var Вложенный_TreeNode in Nodes)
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
