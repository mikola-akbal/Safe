namespace
Safe.Формы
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
				}
			}
		}
	}
}
