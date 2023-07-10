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
			Panel_Файловый_Секрет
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

					Button_Удалить.Left = Правая_Граница - Button_Удалить.Width - 4;

					Button_Загрузить_С_Диска.Left = Button_Удалить.Left - Button_Загрузить_С_Диска.Width - 3;

					TextBox_Имя_Файла.Width = Button_Загрузить_С_Диска.Left - TextBox_Имя_Файла.Left - 4;

					const
					int
					Расстояние_Между_Label_И_TextBox_Длина_Тела = 6;

					Label_Длина_Тела.Left = (Правая_Граница - Label_Длина_Тела.Width - TextBox_Длина_Тела.Width - Расстояние_Между_Label_И_TextBox_Длина_Тела) / 2;

					TextBox_Длина_Тела.Left = Label_Длина_Тела.Right + Расстояние_Между_Label_И_TextBox_Длина_Тела;

					TextBox_Комментарий.Width = Правая_Граница - TextBox_Комментарий.Left - 5;




					ResumeLayout();
				}
			}
		}
	}
}
