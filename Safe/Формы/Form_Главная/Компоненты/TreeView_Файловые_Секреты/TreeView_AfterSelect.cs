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
				private
				void
				TreeView_AfterSelect
				(
					object sender,
					TreeViewEventArgs TreeViewEventArgs
				)
				{
					if (TreeViewEventArgs == null)
					{
						throw
						new
						ArgumentNullException($"TreeViewEventArgs == null");
					}




					var
					Выбранный_TreeNode =
					TreeViewEventArgs.Node;




					if (Выбранный_TreeNode == null)
					{
						throw
						new
						ArgumentNullException($"Выбранный_TreeNode == null");
					}




					Подсветка();




					if (Выбранный_TreeNode is TreeNode_Файловый_Секрет)
					{
						var
						Выбранный_TreeNode_Файлового_Секрета =
						Выбранный_TreeNode as TreeNode_Файловый_Секрет;




						var
						TabPage_Файловые_Секреты =
						Компоненты.TabPage_Файловые_Секреты.Найти();




						if (TabPage_Файловые_Секреты != null)
						{
							var
							Panel_Файловый_Секрет =
							new Panel_Файловый_Секрет
							(
								Id_Файлового_Секрета:		Выбранный_TreeNode_Файлового_Секрета.Id_Файлового_Секрета,
								Размер:						TabPage_Файловые_Секреты.SplitContainer_Файловые_Секреты.Panel2.ClientSize
							);




							TabPage_Файловые_Секреты.SplitContainer_Файловые_Секреты.Panel2.SuspendLayout();




							TabPage_Файловые_Секреты.SplitContainer_Файловые_Секреты.Panel2.Controls.Clear();

							TabPage_Файловые_Секреты.SplitContainer_Файловые_Секреты.Panel2.Controls.Add(Panel_Файловый_Секрет);




							TabPage_Файловые_Секреты.SplitContainer_Файловые_Секреты.Panel2.ResumeLayout();
						}
					}
					else
					{
						throw
						new
						Exception($"Выбранный_TreeNode может быть объектом класса TreeNode_Файловый_Секрет, ничем иным. Тип объекта = {Выбранный_TreeNode.GetType().FullName}.");
					}
				}
			}
		}
	}
}
