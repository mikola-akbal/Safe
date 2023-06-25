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
			Panel_Файловый_Секрет
			{
				private
				void
				Panel_SizeChanged(object sender, EventArgs e)
				{
					SuspendLayout();




					Button_Выбор.Left = Width - Button_Выбор.Width - 4;

					TextBox_Имя.Width = Button_Выбор.Left - TextBox_Имя.Left - 4;

					Button_Удалить.Left = Width - Button_Удалить.Width - 4;

					Button_Загрузить.Left = Button_Удалить.Left - Button_Загрузить.Width - 4;

					TextBox_Имя_Файла.Width = Button_Загрузить.Left - TextBox_Имя_Файла.Left - 4;

					TextBox_Комментарий.Width = Width - TextBox_Комментарий.Left - 5;




					ResumeLayout();
				}
			}
		}
	}
}
