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
				TreeNode_Запись
				{
					/// <summary>
					/// Подсветка TreeNode Записи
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
					}
				}
			}
		}
	}
}
