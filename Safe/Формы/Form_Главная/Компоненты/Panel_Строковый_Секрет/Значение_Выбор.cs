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
			Panel_Строковый_Секрет
			{
				private
				void
				Значение_Выбор()
				{
					var
					Строковый_Секрет =
					Safe.Данные.Изменяемые.Найти_Строковый_Секрет(Id_Строкового_Секрета);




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
						comparisonType:		StringComparison.InvariantCultureIgnoreCase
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
					Safe.Данные.Изменяемые.Получить_Значения_Строковых_Секретов(Строковый_Секрет.Имя);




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
