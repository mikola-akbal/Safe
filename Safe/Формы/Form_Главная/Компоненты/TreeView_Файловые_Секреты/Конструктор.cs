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
				public
				TreeView_Файловые_Секреты(Guid Id_Записи)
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

					AfterSelect += TreeView_AfterSelect;

					NodeMouseClick += TreeView_NodeMouseClick;

					KeyUp += TreeView_KeyUp;

					BeforeSelect += TreeView_BeforeSelect;

					TabIndex = 0;




					ResumeLayout();
				}
			}
		}
	}
}
