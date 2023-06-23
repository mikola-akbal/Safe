using System;
using System.Drawing;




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
			TabPage_Файловые_Секреты
			{
				public
				TabPage_Файловые_Секреты(Guid Id_Записи)
				{
					this.Id_Записи = Id_Записи;




					SuspendLayout();




					Text = "Файловые секреты";

					BackColor = SystemColors.Control;




					ResumeLayout(false);
				}
			}
		}
	}
}
