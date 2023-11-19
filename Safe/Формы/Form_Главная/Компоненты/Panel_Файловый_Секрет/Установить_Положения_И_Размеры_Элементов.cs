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
					TextBox_Имя_Ширина =
					Button_Имя_Выбор.Left - TextBox_Имя.Left - 4;

					if (TextBox_Имя.Width != TextBox_Имя_Ширина)
					{
						TextBox_Имя.Width = TextBox_Имя_Ширина;
					}




					int
					Button_Удалить_Слева =
					Правая_Граница - Button_Удалить.Width - 4;

					if (Button_Удалить.Left != Button_Удалить_Слева)
					{
						Button_Удалить.Left = Button_Удалить_Слева;
					}




					int
					Button_Загрузить_С_Диска_Слева =
					Button_Удалить.Left - Button_Загрузить_В_Safe.Width - 3;

					if (Button_Загрузить_В_Safe.Left != Button_Загрузить_С_Диска_Слева)
					{
						Button_Загрузить_В_Safe.Left = Button_Загрузить_С_Диска_Слева;
					}




					int
					TextBox_Имя_Файла_Ширина =
					Button_Загрузить_В_Safe.Left - TextBox_Имя_Файла.Left - 4;

					if (TextBox_Имя_Файла.Width != TextBox_Имя_Файла_Ширина)
					{
						TextBox_Имя_Файла.Width = TextBox_Имя_Файла_Ширина;
					}




					int
					TextBox_Длина_Слева =
					TextBox_Имя_Файла.Right - TextBox_Длина.Width;

					if (TextBox_Длина.Left != TextBox_Длина_Слева)
					{
						TextBox_Длина.Left = TextBox_Длина_Слева;
					}




					int
					TextBox_Комментарий_Слева =
					Правая_Граница - TextBox_Комментарий.Left - 5;

					if (TextBox_Комментарий.Width != TextBox_Комментарий_Слева)
					{
						TextBox_Комментарий.Width = TextBox_Комментарий_Слева;
					}
				}
			}
		}
	}
}
