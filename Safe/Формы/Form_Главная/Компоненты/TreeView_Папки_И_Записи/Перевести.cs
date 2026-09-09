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
			TreeView_Папки_И_Записи
			{
				public
				void
				Перевести()
				{
					SuspendLayout();

					foreach (var Node in Nodes)
					{
						if (Node is TreeNode_Папка)
						{
							var
							TreeNode_Папка =
							Node as TreeNode_Папка;

							TreeNode_Папка.Перевести();
						}
						else if (Node is TreeNode_Запись)
						{
							var
							TreeNode_Запись =
							Node as TreeNode_Запись;

							TreeNode_Запись.Перевести();
						}
					}

					ResumeLayout(false);
					PerformLayout();
				}
			}
		}
	}
}
