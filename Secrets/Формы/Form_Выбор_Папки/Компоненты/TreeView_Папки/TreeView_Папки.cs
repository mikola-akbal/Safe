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
					ImageList = Изображения;

					TreeViewNodeSorter = new Упорядочить();

					HideSelection = false;

					Создать_TreeNode_Корень();
				}
			}
		}
	}
}
