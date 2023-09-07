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
			TreeView_Файловые_Секреты
			{
				private
				void
				TreeView_NodeMouseClick
				(
					object sender,
					TreeNodeMouseClickEventArgs TreeNodeMouseClickEventArgs
				)
				{
					if (TreeNodeMouseClickEventArgs?.Node == null)
					{
						throw
						new
						ArgumentNullException("TreeNodeMouseClickEventArgs?.Node == null");
					}




					if ((TreeNodeMouseClickEventArgs.Node is TreeNode_Файловый_Секрет) == false)
					{
						throw
						new
						Exception($"TreeNodeMouseClickEventArgs.Node может быть объектом класса TreeNode_Файловый_Секрет, ничем иным. Тип = {TreeNodeMouseClickEventArgs.Node.GetType().FullName}.");
					}




					var
					TreeNode_Файлового_Секрета =
					TreeNodeMouseClickEventArgs.Node as TreeNode_Файловый_Секрет;




					Поместить_В_Список_Явного_Выбора(Имя_Файлового_Секрета: TreeNode_Файлового_Секрета.Text);
				}
			}
		}
	}
}
