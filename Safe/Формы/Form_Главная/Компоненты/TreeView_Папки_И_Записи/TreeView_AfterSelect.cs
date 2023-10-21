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
						ArgumentNullException("TreeViewEventArgs == null");
					}




					var
					Выбранный_TreeNode =
					TreeViewEventArgs.Node;




					if (Выбранный_TreeNode == null)
					{
						throw
						new
						ArgumentNullException("Выбранный_TreeNode == null");
					}




					Подсветка();




					if (Выбранный_TreeNode is TreeNode_Папка)
					{
						var
						Выбранный_TreeNode_Папки =
						Выбранный_TreeNode as TreeNode_Папка;




						var
						Form_Главная =
						Safe.Формы.Form_Главная.Найти();




						if (Form_Главная != null)
						{
							var
							Panel_Папка =
							new
							Panel_Папка
							(
								Id_Папки:		Выбранный_TreeNode_Папки.Id_Папки,
								Размер:			Form_Главная.SplitContainer_Главный.Panel2.ClientSize
							);




							Form_Главная.SplitContainer_Главный.Panel2.SuspendLayout();




							Form_Главная.SplitContainer_Главный.Panel2.Controls.Clear();

							Form_Главная.SplitContainer_Главный.Panel2.Controls.Add(Panel_Папка);




							Form_Главная.SplitContainer_Главный.Panel2.ResumeLayout();
						}
					}
					else if (Выбранный_TreeNode is TreeNode_Запись)
					{
						var
						Выбранный_TreeNode_Записи =
						Выбранный_TreeNode as TreeNode_Запись;




						var
						Form_Главная =
						Safe.Формы.Form_Главная.Найти();




						if (Form_Главная != null)
						{
							var
							Panel_Запись =
							new
							Panel_Запись
							(
								Id_Записи:		Выбранный_TreeNode_Записи.Id_Записи,
								Размер:			Form_Главная.SplitContainer_Главный.Panel2.ClientSize
							);




							Form_Главная.SplitContainer_Главный.Panel2.SuspendLayout();




							Form_Главная.SplitContainer_Главный.Panel2.Controls.Clear();

							Form_Главная.SplitContainer_Главный.Panel2.Controls.Add(Panel_Запись);




							Form_Главная.SplitContainer_Главный.Panel2.ResumeLayout();
						}
					}
					else
					{
						throw
						new
						Exception($"Выбранный_TreeNode может быть объектом класса TreeNode_Папка или TreeNode_Запись, ничем иным. Тип объекта = {Выбранный_TreeNode.GetType().FullName}.");
					}
				}
			}
		}
	}
}
