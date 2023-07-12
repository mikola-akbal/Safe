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
			TreeNode_Запись
			{
				public
				void
				Подсветка()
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
			}
		}
	}
}
