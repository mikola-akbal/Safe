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
			TreeView_Папки_И_Записи : Секреты.Компоненты.TreeView_Папки_И_Записи
			{
				public
				TreeView_Папки_И_Записи()
				{
					AfterSelect += new TreeViewEventHandler(После_Выбора);
				}
			}
		}
	}
}
