namespace Safe.Формы
{
	public
	partial
	class
	Form_Выбор_Папки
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
			TreeView_Папки
			{
				public
				TreeView_Папки()
				{
					/// <remarks>
					/// Создать_TreeNode_Корень() вызывается не из конструктора TreeView_Папки,
					/// а из Form_Выбор_Папки_Load() по той причине,
					/// что Designer портит код формы - добавляет TreeNode_Корень в код формы,
					/// из-за чего каждый раз, при внесении изменений в эту форму, приходится
					/// удалять из файла Designer лишний код.
					/// </remarks>

					ImageList = Изображения;

					TreeViewNodeSorter = new Упорядочить();

					AfterSelect += TreeView_AfterSelect;
				}
			}
		}
	}
}
