using System.Windows.Forms;




namespace Секреты
{
	public
	static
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
			}
		}
	}
}
