using System;
using System.Collections.Generic;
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
					Словарь =
					Сейф.Данные.Изменяемые.Получить_Имена_Строковых_Секретов();




					Словарь.Удалить(TextBox_Имя.Text);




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




				private
				void
				Button_Значение_Выбор_Click(object sender, EventArgs e)
				{
					var
					Строковый_Секрет =
					Сейф.Данные.Изменяемые.Найти_Строковый_Секрет(Id_Строкового_Секрета);




					if (Строковый_Секрет == null)
					{
						throw
						new
						Exception($"Строковый_Секрет == null - так быть не должно. Id_Строкового_Секрета = {Id_Строкового_Секрета}.");
					}




					bool
					Встречается_Пароль =
					Строковый_Секрет.Имя.IndexOf
					(
						value:				"Пароль",
						comparisonType:		StringComparison.InvariantCultureIgnoreCase
					) >= 0;




					bool
					Встречается_Password =
					Строковый_Секрет.Имя.IndexOf
					(
						value:				"Password",
						comparisonType:		StringComparison.InvariantCultureIgnoreCase
					) >= 0;




					bool
					Встречается_CVC =
					Строковый_Секрет.Имя.IndexOf
					(
						value:				"CVC",
						comparisonType:		StringComparison.InvariantCulture
					) >= 0;




					if
					(
						Встречается_Пароль ||
						Встречается_Password ||
						Встречается_CVC
					)
					{
						return;
					}




					var
					Словарь =
					Сейф.Данные.Изменяемые.Получить_Значения_Строковых_Секретов(Строковый_Секрет.Имя);




					Словарь.Удалить(TextBox_Значение.Text);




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




					foreach (string Значение in Список)
					{
						var
						Пункт_Меню =
						new ToolStripMenuItem();

						Пункт_Меню.Text = Значение;

						Пункт_Меню.Click += delegate (object sender_2, EventArgs e_2) { TextBox_Значение.Text = Значение; };

						Контекстное_Меню.Items.Add(Пункт_Меню);
					}




					Контекстное_Меню.Font = Font;

					Контекстное_Меню.ShowImageMargin = false;




					Контекстное_Меню.Show
					(
						control:	Button_Значение_Выбор,
						position:	new Point
										(
											x: (-1) * Контекстное_Меню.Width + Button_Значение_Выбор.Width - 1,
											y: Button_Значение_Выбор.Height
										)
					);
				}
			}
		}
	}
}
