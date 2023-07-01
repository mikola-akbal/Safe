using System;
using System.Drawing;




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
			Panel_Запись
			{
				private
				void
				Panel_SizeChanged(object sender, EventArgs e)
				{
					SuspendLayout();




					TextBox_Имя.Width = Width - TextBox_Имя.Left - 5;

					TextBox_Комментарий.Width = Width - TextBox_Комментарий.Left - 5;

					TabControl_Секреты.Size =
					new Size
					(
						width:		Width - TabControl_Секреты.Left - 5,
						height:		Height - TabControl_Секреты.Top - 5
					);




					ResumeLayout();
				}
			}
		}
	}
}
