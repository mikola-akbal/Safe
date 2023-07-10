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
			Panel_Папка
			{
				private
				void
				Panel_SizeChanged(object sender, EventArgs e)
				{
					SuspendLayout();




					TextBox_Имя.Width = Width - TextBox_Имя.Left - 5;

					TextBox_Комментарий.Width = Width - TextBox_Комментарий.Left - 5;




					ResumeLayout();
				}
			}
		}
	}
}
