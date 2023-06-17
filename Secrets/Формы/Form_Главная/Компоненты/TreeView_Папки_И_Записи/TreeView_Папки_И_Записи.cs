using System.Windows.Forms;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Главная
	{
		private
		partial
		class
		Компоненты
		{
			/// <summary>
			/// TreeView Папок и Записей
			/// </summary>
			public
			partial
			class
			TreeView_Папки_И_Записи : TreeView
			{
				public
				TreeView_Папки_И_Записи()
				{
					ImageList = Изображения;

					TreeViewNodeSorter = new Упорядочить();

					AfterSelect += new TreeViewEventHandler(TreeView_AfterSelect);

					HideSelection = false;
				}
			}
		}
	}
}
