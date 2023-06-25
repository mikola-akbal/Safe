using System;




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
			TabPage_Основное
			{
				private
				void
				TabPage_SizeChanged(object sender, EventArgs e)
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
