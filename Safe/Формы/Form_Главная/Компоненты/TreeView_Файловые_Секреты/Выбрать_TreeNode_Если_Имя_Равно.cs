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
			TreeView_Файловые_Секреты
			{
				/// <summary>
				/// Выбирает TreeNode, если Имя равно указанному
				/// </summary>
				public
				void
				Выбрать_TreeNode_Если_Имя_Равно(string Имя)
				{
					foreach (var TreeNode in Nodes)
					{
						if (TreeNode is TreeNode_Файловый_Секрет)
						{
							var
							TreeNode_Файлового_Секрета =
							TreeNode as TreeNode_Файловый_Секрет;




							int
							Результат_Сравнения =
							string.Compare
							(
								strA:				TreeNode_Файлового_Секрета.Text,
								strB:				Имя,
								comparisonType:		StringComparison.InvariantCultureIgnoreCase
							);




							if (Результат_Сравнения == 0)
							{
								SelectedNode =
								TreeNode_Файлового_Секрета;




								return;
							}
						}
						else
						{
							throw
							new
							Exception($"TreeNode может быть объектом класса TreeNode_Файловый_Секрет, ничем иным. Тип = {TreeNode.GetType().FullName}.");
						}
					}
				}
			}
		}
	}
}
