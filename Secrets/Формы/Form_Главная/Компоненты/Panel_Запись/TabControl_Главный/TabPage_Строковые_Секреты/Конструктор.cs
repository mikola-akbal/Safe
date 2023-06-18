using System;
using System.Drawing;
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
			public
			partial
			class
			Panel_Запись
			{
				private
				partial
				class
				TabControl_Главный
				{
					private
					partial
					class
					TabPage_Строковые_Секреты
					{
						public
						TabPage_Строковые_Секреты(Guid Id_Записи)
						{
							this.Id_Записи = Id_Записи;




							SplitContainer_Строковые_Секреты = new SplitContainer();

							ListBox_Строковые_Секреты_ = new ListBox_Строковые_Секреты(Id_Записи);




							SuspendLayout();




							Name = "TabPage_Строковые_Секреты";

							Text = "Строковые секреты";

							BackColor = SystemColors.Control;

							TabIndex = 1;




							SplitContainer_Строковые_Секреты.Name = "SplitContainer_Строковые_Секреты";

							SplitContainer_Строковые_Секреты.Dock = DockStyle.Fill;

							SplitContainer_Строковые_Секреты.Orientation = Orientation.Vertical;

							SplitContainer_Строковые_Секреты.TabIndex = 0;




							SplitContainer_Строковые_Секреты.Panel1.Controls.Add(ListBox_Строковые_Секреты_);

							Controls.Add(SplitContainer_Строковые_Секреты);




							ResumeLayout(false);
						}
					}
				}
			}
		}
	}
}
