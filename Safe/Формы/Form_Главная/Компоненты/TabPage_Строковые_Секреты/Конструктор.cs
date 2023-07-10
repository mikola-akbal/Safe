using System;
using System.Drawing;
using System.Windows.Forms;




namespace Safe.Формы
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
			TabPage_Строковые_Секреты
			{
				public
				TabPage_Строковые_Секреты(Guid Id_Записи)
				{
					this.Id_Записи = Id_Записи;




					SplitContainer_Строковые_Секреты = new SplitContainer();

					TreeView_Строковые_Секреты = new TreeView_Строковые_Секреты(Id_Записи);




					SuspendLayout();




					Text = "Строковые Секреты";

					BackColor = SystemColors.Control;




					SplitContainer_Строковые_Секреты.Dock = DockStyle.Fill;

					SplitContainer_Строковые_Секреты.Orientation = Orientation.Vertical;

					SplitContainer_Строковые_Секреты.SplitterDistance =
					(int)
					Math.Round
					(
						(double)Splitter *
						(double)SplitContainer_Строковые_Секреты.Width
					);

					SplitContainer_Строковые_Секреты.SplitterMoved += new SplitterEventHandler(SplitContainer_SplitterMoved);

					SplitContainer_Строковые_Секреты.TabIndex = 0;




					SplitContainer_Строковые_Секреты.Panel1.Padding =
					new Padding(all: 5);




					SplitContainer_Строковые_Секреты.Panel1.Controls.Add(TreeView_Строковые_Секреты);

					Controls.Add(SplitContainer_Строковые_Секреты);




					ResumeLayout();
				}
			}
		}
	}
}
