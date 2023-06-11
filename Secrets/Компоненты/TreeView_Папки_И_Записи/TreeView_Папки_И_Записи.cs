using System.Windows.Forms;




namespace Секреты.Компоненты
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
			ImageList = Компоненты.Изображения.Папки_И_Записи;

			TreeViewNodeSorter = new Упорядочить();
		}
	}
}
