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
			Panel_Строковый_Секрет
			{
				private
				void
				Panel_SizeChanged(object sender, EventArgs e)
				{
					TextBox_Имя.Width = Width - TextBox_Имя.Left - 5;

					GroupBox_Значение_Строкового_Секрета.Width = Width - GroupBox_Значение_Строкового_Секрета.Left - 5;

					TextBox_Комментарий.Width = Width - TextBox_Комментарий.Left - 5;
				}
			}
		}
	}
}
