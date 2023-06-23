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
				Button_Копировать_Click(object sender, EventArgs e)
				{
					string
					Значение =
					TextBox_Значение.Text;




					if (Значение == null ||
						Значение == String.Empty)
					{
						Clipboard.Clear();

						return;
					}




					Clipboard.SetText(Значение);
				}




				private
				void
				Button_Видимость_Click(object sender, EventArgs e)
				{
					if (TextBox_Значение.PasswordChar == 0)
					{
						TextBox_Значение.PasswordChar = Char_Скрытый_Символ;
					}
					else
					{
						TextBox_Значение.PasswordChar = (Char)0;
					}
				}




				private
				void
				Button_Генерирование_Пароля_Click(object sender, EventArgs e)
				{
					var
					Form_Генерирование_Пароля =
					new Form_Генерирование_Пароля(Id_Строкового_Секрета);




					Form_Генерирование_Пароля.ShowDialog();
				}




				private
				void
				Button_Имя_Выбор_Click(object sender, EventArgs e)
				{
					var
					Имена_Строковых_Секретов =
					Секреты.Данные.Изменяемые.Получить_Имена_Строковых_Секретов();




					if (Имена_Строковых_Секретов.Count == 0)
					{
						return;
					}




					var
					Контекстное_Меню =
					new ContextMenuStrip();




					foreach (string Имя_Строкового_Секрета in Имена_Строковых_Секретов)
					{
						var
						Пункт_Меню =
						new ToolStripMenuItem();

						Пункт_Меню.Text = Имя_Строкового_Секрета;

						Пункт_Меню.Click += delegate (object sender_2, EventArgs e_2) { TextBox_Имя.Text = Имя_Строкового_Секрета; };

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




				private
				void
				Button_Значение_Выбор_Click(object sender, EventArgs e)
				{

				}
			}
		}
	}
}
