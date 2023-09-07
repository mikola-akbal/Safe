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
			Panel_Файловый_Секрет
			{
				private
				void
				Button_Имя_Копировать_Click(object sender, EventArgs e)
				{
					Form_Напоминание.Напоминание(this);




					Буфер_Обмена.Поместить_Текст(TextBox_Имя.Text);
				}




				private
				void
				Button_Имя_Вставить_Click(object sender, EventArgs e)
				{
					Form_Напоминание.Напоминание(this);




					if (Clipboard.ContainsText())
					{
						string
						Текст =
						Clipboard.GetText(format: TextDataFormat.UnicodeText);




						TextBox_Имя.Text = Текст;
					}
				}




				private
				void
				Button_Имя_Выбор_Click(object sender, EventArgs e)
				{
					Form_Напоминание.Напоминание(this);




					Имя_Выбор();
				}




				private
				void
				Button_Сохранить_На_Диск_Click(object sender, EventArgs e)
				{
					Form_Напоминание.Напоминание(this);




					Сохранить_На_Диск();
				}




				private
				void
				Button_Загрузить_С_Диска_Click(object sender, EventArgs e)
				{
					Form_Напоминание.Напоминание(this);




					Загрузить_С_Диска();
				}




				private
				void
				Button_Удалить_Click(object sender, EventArgs e)
				{
					Form_Напоминание.Напоминание(this);




					Удалить_Файл();
				}
			}
		}
	}
}
