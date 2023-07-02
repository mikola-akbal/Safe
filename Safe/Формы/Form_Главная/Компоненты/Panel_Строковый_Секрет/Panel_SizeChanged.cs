using System;
using System.Drawing;
using System.Windows.Forms;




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
			Panel_Строковый_Секрет
			{
				private
				void
				Panel_SizeChanged(object sender, EventArgs e)
				{
					SuspendLayout();




					bool
					Вертикальный_Scroll =
					TextBox_Комментарий.Bottom > Height - 5;




					int
					Правая_Граница =
					Width;

					if (Вертикальный_Scroll)
					{
						Правая_Граница -= SystemInformation.VerticalScrollBarWidth;
					}




					Button_Имя_Выбор.Left = Правая_Граница - Button_Имя_Выбор.Width - 4;

					TextBox_Имя.Width = Button_Имя_Выбор.Left - TextBox_Имя.Left - 4;

					Button_Значение_Выбор.Left = Правая_Граница - Button_Значение_Выбор.Width - 4;

					TextBox_Значение.Width = Button_Значение_Выбор.Left - TextBox_Значение.Left - 4;

					Button_Генерирование_Пароля.Left = Button_Значение_Выбор.Left;

					TextBox_Комментарий.Width = Правая_Граница - TextBox_Комментарий.Left - 5;




					ResumeLayout();
				}
			}
		}
	}
}
