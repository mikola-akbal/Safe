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
		public
		static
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
					SuspendLayout();




					Button_Имя_Выбор.Left = Width - Button_Имя_Выбор.Width - 4;

					TextBox_Имя.Width = Button_Имя_Выбор.Left - TextBox_Имя.Left - 4;

					Button_Значение_Выбор.Left = Width - Button_Значение_Выбор.Width - 4;

					TextBox_Значение.Width = Button_Значение_Выбор.Left - TextBox_Значение.Left - 4;

					Button_Генерирование_Пароля.Left = Button_Значение_Выбор.Left;

					TextBox_Комментарий.Width = Width - TextBox_Комментарий.Left - 5;




					ResumeLayout();
				}
			}
		}
	}
}
