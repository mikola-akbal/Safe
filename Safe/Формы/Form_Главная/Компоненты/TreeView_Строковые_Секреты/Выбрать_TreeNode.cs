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
			TreeView_Строковые_Секреты
			{
				/// <summary>
				/// Выбирает TreeNode - или последний явно выбранный или первый в списке
				/// </summary>
				private
				void
				Выбрать_TreeNode()
				{
					foreach (string Имя_Явно_Выбранного_Строкового_Секрета in Список_Явного_Выбора)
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
									strB:				Имя_Явно_Выбранного_Строкового_Секрета,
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




					if (Nodes.Count == 0)
					{
						return;
					}




					SelectedNode =
					Nodes[0];
				}
			}
		}
	}
}
