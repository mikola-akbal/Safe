using System;
using System.Collections.Generic;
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
				Button_Сохранить_На_Диск_Click(object sender, EventArgs e)
				{

				}




				private
				void
				Button_Загрузить_С_Диска_Click(object sender, EventArgs e)
				{

				}




				private
				void
				Button_Удалить_Click(object sender, EventArgs e)
				{

				}




				private
				void
				Button_Выбор_Click(object sender, EventArgs e)
				{
					var
					Имена_Файловых_Секретов =
					Секреты.Данные.Изменяемые.Получить_Имена_Файловых_Секретов();




					if (Имена_Файловых_Секретов.Count == 0)
					{
						return;
					}




					var
					Список =
					new List<string>(Имена_Файловых_Секретов);




					Список.Sort();




					var
					Контекстное_Меню =
					new ContextMenuStrip();




					foreach (string Имя in Список)
					{
						var
						Пункт_Меню =
						new ToolStripMenuItem();

						Пункт_Меню.Text = Имя;

						Пункт_Меню.Click += delegate (object sender_2, EventArgs e_2) { TextBox_Имя.Text = Имя; };

						Контекстное_Меню.Items.Add(Пункт_Меню);
					}




					Контекстное_Меню.Font = Font;

					Контекстное_Меню.ShowImageMargin = false;




					Контекстное_Меню.Show
					(
						control:	Button_Выбор,
						position:	new Point
										(
											x: (-1) * Контекстное_Меню.Width + Button_Выбор.Width - 1,
											y: Button_Выбор.Height
										)
					);
				}
			}
		}
	}
}
