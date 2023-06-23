using System.Windows.Forms;




namespace Секреты.Формы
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

					AfterSelect += new TreeViewEventHandler(TreeView_AfterSelect);
				}
			}
		}
	}
}
