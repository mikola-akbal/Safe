using Safe.Сущности;

namespace
Safe.Формы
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
				Button_Имя_Копировать_Click(object sender, EventArgs e)
				{
					Буфер_Обмена.Поместить_Текст(TextBox_Имя.Text);
				}




				private
				void
				Button_Значение_Копировать_Click(object sender, EventArgs e)
				{
					if (TextBox_Значение.PasswordChar == Char_Скрытый_Символ)
					{
						Буфер_Обмена.Поместить_Текст_На_Время
						(
							Текст:				TextBox_Значение.Text,
							Миллисекунды:		15 * 1000
						);
					}
					else
					{
						Буфер_Обмена.Поместить_Текст(TextBox_Значение.Text);
					}
				}




				private
				void
				Button_Меню_Click(object sender, EventArgs EventArgs)
				{
					var
					Строковый_Секрет =
					Safe.Workset.Данные.Изменяемые.Найти_Строковый_Секрет(Id_Строкового_Секрета);

					if (Строковый_Секрет == null)
					{
						throw
						new
						Exception($"Строковый_Секрет == null - так быть не должно. Id_Строкового_Секрета = {Id_Строкового_Секрета}.");
					}




					var
					Контекстное_Меню =
					new
					ContextMenuStrip();




					var
					Пункт_Меню_Сгенерировать_Пароль =
					new
					ToolStripMenuItem();

					Пункт_Меню_Сгенерировать_Пароль.Text = Перевод.Получить("Сгенерировать пароль");

					Пункт_Меню_Сгенерировать_Пароль.Image = Properties.Resources.Нули_И_Единицы_16;

					Пункт_Меню_Сгенерировать_Пароль.Click += delegate (object sender, EventArgs e) { Сгенерировать_Пароль(); };

					Контекстное_Меню.Items.Add(Пункт_Меню_Сгенерировать_Пароль);




					if (Строковый_Секрет.Параметры_Генерирования_Пароля != null)
					{
						var
						Пункт_Меню_Удалить_Параметры_Генерирования_Пароля =
						new
						ToolStripMenuItem();

						Пункт_Меню_Удалить_Параметры_Генерирования_Пароля.Text = Перевод.Получить("Удалить параметры генерирования пароля");

						Пункт_Меню_Удалить_Параметры_Генерирования_Пароля.Image = Properties.Resources.Удалить_Нули_И_Единицы_16;

						Пункт_Меню_Удалить_Параметры_Генерирования_Пароля.Click += delegate (object sender, EventArgs e) { Удалить_Параметры_Генерирования_Пароля(); };

						Контекстное_Меню.Items.Add(Пункт_Меню_Удалить_Параметры_Генерирования_Пароля);
					}




					Контекстное_Меню.Items.Add(new ToolStripSeparator());




					var
					Пункт_Меню_Создать_TOTP =
					new
					ToolStripMenuItem();

					Пункт_Меню_Создать_TOTP.Text = Перевод.Получить("Создать TOTP");

					Пункт_Меню_Создать_TOTP.Image = Properties.Resources.Чёрная_Точка_16;

					Пункт_Меню_Создать_TOTP.Click += delegate (object sender, EventArgs e) { Создать_TOTP(); };

					Контекстное_Меню.Items.Add(Пункт_Меню_Создать_TOTP);




					Контекстное_Меню.Show(Cursor.Position);
				}




				private
				void
				Button_Значение_Вставить_Click(object sender, EventArgs e)
				{
					if (Clipboard.ContainsText())
					{
						string
						Текст =
						Clipboard.GetText(format: TextDataFormat.UnicodeText);




						TextBox_Значение.Text = Текст;
					}
				}
			}
		}
	}
}
