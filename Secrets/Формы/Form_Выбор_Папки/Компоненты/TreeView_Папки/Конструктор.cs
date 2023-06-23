using System.Windows.Forms;




namespace Секреты.Формы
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
					Создать_TreeNode_Корень();

					ImageList = Изображения;

					TreeViewNodeSorter = new Упорядочить();

					AfterSelect += new TreeViewEventHandler(TreeView_AfterSelect);
				}
			}
		}
	}
}
