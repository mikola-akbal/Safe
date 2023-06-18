using System;
using System.Drawing;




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
					TabPage_Файловые_Секреты
					{
						public
						TabPage_Файловые_Секреты(Guid Id_Записи)
						{
							this.Id_Записи = Id_Записи;




							SuspendLayout();




							Name = "TabPage_Файловые_Секреты";

							Text = "Файловые секреты";

							BackColor = SystemColors.Control;

							TabIndex = 2;




							ResumeLayout(false);
						}
					}
				}
			}
		}
	}
}
