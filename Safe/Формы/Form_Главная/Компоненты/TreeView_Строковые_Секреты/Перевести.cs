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
				public
				void
				Перевести()
				{
					SuspendLayout();

					Установить_Контекстное_Меню();

					foreach(var Node in Nodes)
					{
						if (Node is TreeNode_Строковый_Секрет)
						{
							var
							TreeNode_Строковый_Секрет =
							Node as TreeNode_Строковый_Секрет;

							TreeNode_Строковый_Секрет.Перевести();
						}
					}

					ResumeLayout(false);
					PerformLayout();
				}
			}
		}
	}
}
