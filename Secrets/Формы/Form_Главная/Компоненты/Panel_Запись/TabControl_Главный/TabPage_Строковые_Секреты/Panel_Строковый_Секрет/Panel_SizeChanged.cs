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
					public
					partial
					class
					TabPage_Строковые_Секреты
					{
						private
						partial
						class
						Panel_Строковый_Секрет
						{
							private
							void
							Panel_SizeChanged(object sender, EventArgs e)
							{
								TextBox_Имя.Width = Width - TextBox_Имя.Left - 5;

								TextBox_Значение.Width = Width - TextBox_Значение.Left - 5;

								TextBox_Комментарий.Width = Width - TextBox_Комментарий.Left - 5;
							}
						}
					}
				}
			}
		}
	}
}
