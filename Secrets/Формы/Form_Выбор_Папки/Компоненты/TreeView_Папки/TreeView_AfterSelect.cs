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
			public
			partial
			class
			TreeView_Папки
			{
				private
				void
				TreeView_AfterSelect
				(
					object sender,
					TreeViewEventArgs e
				)
				{
					Подсветка();
				}
			}
		}
	}
}
