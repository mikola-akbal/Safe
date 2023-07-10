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
				Имя_Выбор()
				{
					var
					Словарь =
					Safe.Данные.Изменяемые.Получить_Имена_Файловых_Секретов();




					var
					Список =
					Словарь.Список_Наиболее_Частых(20);




					if (Список.Count == 0)
					{
						return;
					}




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
						control:	Button_Имя_Выбор,
						position:	new Point
										(
											x: (-1) * Контекстное_Меню.Width + Button_Имя_Выбор.Width - 1,
											y: Button_Имя_Выбор.Height
										)
					);
				}
			}
		}
	}
}
