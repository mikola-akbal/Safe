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
			TreeView_Строковые_Секреты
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
						if (TreeNode is TreeNode_Строковый_Секрет)
						{
							var
							TreeNode_Строкового_Секрета =
							TreeNode as TreeNode_Строковый_Секрет;




							int
							Результат_Сравнения =
							string.Compare
							(
								strA:				TreeNode_Строкового_Секрета.Text,
								strB:				Имя,
								comparisonType:		StringComparison.InvariantCultureIgnoreCase
							);




							if (Результат_Сравнения == 0)
							{
								SelectedNode =
								TreeNode_Строкового_Секрета;




								return;
							}
						}
						else
						{
							throw
							new
							Exception($"TreeNode может быть объектом класса TreeNode_Строковый_Секрет, ничем иным. Тип = {TreeNode.GetType().FullName}.");
						}
					}
				}
			}
		}
	}
}
