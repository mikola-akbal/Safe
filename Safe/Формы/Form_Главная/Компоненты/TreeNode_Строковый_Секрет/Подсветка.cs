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
			TreeNode_Строковый_Секрет
			{
				public
				void
				Подсветка()
				{
					if (TreeView.SelectedNode == this)
					{
						if (ForeColor != Сейф.Цвета.TreeNode.Выбранный.Текст)
						{
							ForeColor = Сейф.Цвета.TreeNode.Выбранный.Текст;
						}

						if (BackColor != Сейф.Цвета.TreeNode.Выбранный.Фон)
						{
							BackColor = Сейф.Цвета.TreeNode.Выбранный.Фон;
						}
					}
					else
					{
						if (ForeColor != Сейф.Цвета.TreeNode.Невыбранный.Текст)
						{
							ForeColor = Сейф.Цвета.TreeNode.Невыбранный.Текст;
						}

						if (BackColor != Сейф.Цвета.TreeNode.Невыбранный.Фон)
						{
							BackColor = Сейф.Цвета.TreeNode.Невыбранный.Фон;
						}
					}
				}
			}
		}
	}
}
