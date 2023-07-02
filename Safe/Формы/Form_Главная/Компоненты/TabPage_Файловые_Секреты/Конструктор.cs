using System;
using System.Drawing;
using System.Windows.Forms;




namespace Сейф.Формы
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
			TabPage_Файловые_Секреты
			{
				public
				TabPage_Файловые_Секреты(Guid Id_Записи)
				{
					this.Id_Записи = Id_Записи;




					SplitContainer_Файловые_Секреты = new SplitContainer();

					TreeView_Файловые_Секреты = new TreeView_Файловые_Секреты(Id_Записи);




					SuspendLayout();




					Text = "Файловые Секреты";

					BackColor = SystemColors.Control;




					SplitContainer_Файловые_Секреты.Dock = DockStyle.Fill;

					SplitContainer_Файловые_Секреты.Orientation = Orientation.Vertical;

					SplitContainer_Файловые_Секреты.SplitterDistance =
					(int)
					Math.Round
					(
						(double)Splitter *
						(double)SplitContainer_Файловые_Секреты.Width
					);

					SplitContainer_Файловые_Секреты.SplitterMoved += new SplitterEventHandler(SplitContainer_SplitterMoved);

					SplitContainer_Файловые_Секреты.TabIndex = 0;




					SplitContainer_Файловые_Секреты.Panel1.Padding =
					new Padding(all: 5);




					SplitContainer_Файловые_Секреты.Panel1.Controls.Add(TreeView_Файловые_Секреты);

					Controls.Add(SplitContainer_Файловые_Секреты);




					ResumeLayout();
				}
			}
		}
	}
}
