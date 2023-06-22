using System.Windows.Forms;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Выбор_Папки
	{
		private
		partial
		class
		Компоненты
		{
			/// <summary>
			/// TreeView Папок
			/// </summary>
			public
			partial
			class
			TreeView_Папки : TreeView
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
