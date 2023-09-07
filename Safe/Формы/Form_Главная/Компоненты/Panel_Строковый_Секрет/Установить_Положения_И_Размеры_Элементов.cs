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
				Установить_Положения_И_Размеры_Элементов()
				{
					bool
					Присутствует_Вертикальный_Scroll =
					TextBox_Комментарий.Bottom > Height - 5;




					int
					Правая_Граница =
					Width;

					if (Присутствует_Вертикальный_Scroll)
					{
						Правая_Граница -= SystemInformation.VerticalScrollBarWidth;
					}




					int
					Button_Имя_Выбор_Слева =
					Правая_Граница - Button_Имя_Выбор.Width - 4;

					if (Button_Имя_Выбор.Left != Button_Имя_Выбор_Слева)
					{
						Button_Имя_Выбор.Left = Button_Имя_Выбор_Слева;
					}




					int
					Button_Имя_Вставить_Слева =
					Button_Имя_Выбор.Left - Button_Имя_Вставить.Width - 3;

					if (Button_Имя_Вставить.Left != Button_Имя_Вставить_Слева)
					{
						Button_Имя_Вставить.Left = Button_Имя_Вставить_Слева;
					}




					int
					TextBox_Имя_Ширина =
					Button_Имя_Вставить.Left - TextBox_Имя.Left - 4;

					if (TextBox_Имя.Width != TextBox_Имя_Ширина)
					{
						TextBox_Имя.Width = TextBox_Имя_Ширина;
					}




					int
					Button_Значение_Выбор_Слева =
					Правая_Граница - Button_Значение_Выбор.Width - 4;

					if (Button_Значение_Выбор.Left != Button_Значение_Выбор_Слева)
					{
						Button_Значение_Выбор.Left = Button_Значение_Выбор_Слева;
					}




					int
					TextBox_Значение_Ширина =
					Button_Значение_Выбор.Left - TextBox_Значение.Left - 4;

					if (TextBox_Значение.Width != TextBox_Значение_Ширина)
					{
						TextBox_Значение.Width = TextBox_Значение_Ширина;
					}




					int
					Button_Генерирование_Пароля_Слева =
					Button_Значение_Выбор.Left;

					if (Button_Генерирование_Пароля.Left != Button_Генерирование_Пароля_Слева)
					{
						Button_Генерирование_Пароля.Left = Button_Генерирование_Пароля_Слева;
					}




					int
					Button_Значение_Вставить_Слева =
					Button_Значение_Выбор.Left;

					if (Button_Значение_Вставить.Left != Button_Значение_Вставить_Слева)
					{
						Button_Значение_Вставить.Left = Button_Значение_Вставить_Слева;
					}




					int
					TextBox_Комментарий_Ширина =
					Правая_Граница - TextBox_Комментарий.Left - 5;

					if (TextBox_Комментарий.Width != TextBox_Комментарий_Ширина)
					{
						TextBox_Комментарий.Width = TextBox_Комментарий_Ширина;
					}
				}
			}
		}
	}
}
