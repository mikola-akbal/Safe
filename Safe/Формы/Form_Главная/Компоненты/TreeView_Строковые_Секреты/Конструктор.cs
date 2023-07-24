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
				public
				TreeView_Строковые_Секреты(Guid Id_Записи)
				{
					this.Id_Записи = Id_Записи;




					SuspendLayout();




					Отобразить();

					Установить_Контекстное_Меню();




					Dock = DockStyle.Fill;

					ImageList = Изображения;

					TreeViewNodeSorter = new Упорядочить();

					ShowRootLines = false;

					ShowLines = false;

					AfterSelect += new TreeViewEventHandler(TreeView_AfterSelect);

					NodeMouseClick += new TreeNodeMouseClickEventHandler(TreeView_NodeMouseClick);

					KeyUp += new KeyEventHandler(TreeView_KeyUp);

					BeforeSelect += new TreeViewCancelEventHandler(TreeView_BeforeSelect);

					TabIndex = 0;




					ResumeLayout();
				}
			}
		}
	}
}
