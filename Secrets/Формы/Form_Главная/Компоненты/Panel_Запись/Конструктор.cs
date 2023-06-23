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
			Panel_Запись
			{
				public
				Panel_Запись(Guid Id_Записи)
				{
					this.Id_Записи = Id_Записи;




					TabControl_Главный = new TabControl_Главный(Id_Записи);




					SuspendLayout();




					Dock = DockStyle.Fill;

					Padding =
					new Padding
					(
						left: 5,
						top: 5,
						right: 3,
						bottom: 4
					);

					TabIndex = 0;




					Controls.Add(TabControl_Главный);




					ResumeLayout(false);
				}
			}
		}
	}
}
