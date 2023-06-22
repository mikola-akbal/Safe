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

					Button_Генерирование_Пароля.Left = TextBox_Имя.Right - Button_Генерирование_Пароля.Width + 1;

					TextBox_Значение.Width = Button_Генерирование_Пароля.Left - TextBox_Значение.Left - 5 + 1;

					TextBox_Комментарий.Width = Width - TextBox_Комментарий.Left - 5;
				}
			}
		}
	}
}
