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
				public
				void
				Перевести()
				{
					Установить_Контекстное_Меню();

					foreach (var Node in Nodes)
					{
						if (Node is TreeNode_Файловый_Секрет)
						{
							var
							TreeNode_Файловый_Секрет =
							Node as TreeNode_Файловый_Секрет;

							TreeNode_Файловый_Секрет.Перевести();
						}
					}
				}
			}
		}
	}
}
