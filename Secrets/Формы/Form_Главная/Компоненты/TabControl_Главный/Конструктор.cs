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
			TabControl_Главный
			{
				public
				TabControl_Главный(Guid Id_Записи)
				{
					this.Id_Записи = Id_Записи;




					TabPage_Основное = new TabPage_Основное(Id_Записи);

					TabPage_Строковые_Секреты = new TabPage_Строковые_Секреты(Id_Записи);

					TabPage_Файловые_Секреты = new TabPage_Файловые_Секреты(Id_Записи);




					SuspendLayout();




					Dock = DockStyle.Fill;

					SelectedIndex = Выбранная_Закладка;

					SelectedIndexChanged += new EventHandler(TabControl_SelectedIndexChanged);




					int
					TabIndex = 0;




					TabPage_Основное.TabIndex = TabIndex++;

					TabPage_Строковые_Секреты.TabIndex = TabIndex++;

					TabPage_Файловые_Секреты.TabIndex = TabIndex++;




					Controls.Add(TabPage_Основное);

					Controls.Add(TabPage_Строковые_Секреты);

					Controls.Add(TabPage_Файловые_Секреты);




					ResumeLayout(false);
				}
			}
		}
	}
}
