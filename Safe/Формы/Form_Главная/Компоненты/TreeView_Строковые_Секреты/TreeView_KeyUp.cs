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
				private
				void
				TreeView_KeyUp(object sender, KeyEventArgs e)
				{
					if (SelectedNode == null)
					{
						return;
					}




					if ((SelectedNode is TreeNode_Строковый_Секрет) == false)
					{
						throw
						new
						Exception($"SelectedNode может быть объектом класса TreeNode_Строковый_Секрет, ничем иным. Тип = {SelectedNode.GetType().FullName}.");
					}




					var
					TreeNode_Строкового_Секрета =
					SelectedNode as TreeNode_Строковый_Секрет;




					Поместить_В_Список_Явного_Выбора(Имя_Строкового_Секрета: TreeNode_Строкового_Секрета.Text);
				}
			}
		}
	}
}
