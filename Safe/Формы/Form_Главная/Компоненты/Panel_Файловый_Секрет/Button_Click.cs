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
					Буфер_Обмена.Поместить_Текст(TextBox_Имя.Text);
				}




				private
				void
				Button_Имя_Выбор_Click(object sender, EventArgs e)
				{
					Имя_Выбор();
				}




				private
				void
				Button_Сохранить_На_Диск_Click(object sender, EventArgs e)
				{
					Сохранить_На_Диск();
				}




				private
				void
				Button_Загрузить_С_Диска_Click(object sender, EventArgs e)
				{
					Загрузить_В_Safe();
				}




				private
				void
				Button_Удалить_Click(object sender, EventArgs e)
				{
					Удалить_Файл();
				}
			}
		}
	}
}
