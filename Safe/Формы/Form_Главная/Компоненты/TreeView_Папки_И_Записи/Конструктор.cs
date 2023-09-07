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
				TreeView_Папки_И_Записи()
				{
					ImageList = Изображения;

					TreeViewNodeSorter = new Упорядочить();

					AfterSelect += TreeView_AfterSelect;

					NodeMouseClick += TreeView_NodeMouseClick;

					KeyUp += TreeView_KeyUp;

					BeforeSelect += TreeView_BeforeSelect;
				}
			}
		}
	}
}
