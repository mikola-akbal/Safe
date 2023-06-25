using System;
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
			TreeView_Файловые_Секреты
			{
				public
				TreeView_Файловые_Секреты(Guid Id_Записи)
				{
					this.Id_Записи = Id_Записи;




					SuspendLayout();




					Отобразить();

					Установить_Контекстное_Меню();




					Dock = DockStyle.Fill;

					ImageList = Изображения;

					ShowRootLines = false;

					ShowLines = false;

					AfterSelect += new TreeViewEventHandler(TreeView_AfterSelect);

					TabIndex = 0;




					ResumeLayout(false);
				}
			}
		}
	}
}
