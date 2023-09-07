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
					Button_Удалить_Слева =
					Правая_Граница - Button_Удалить.Width - 4;

					if (Button_Удалить.Left != Button_Удалить_Слева)
					{
						Button_Удалить.Left = Button_Удалить_Слева;
					}




					int
					Button_Загрузить_С_Диска_Слева =
					Button_Удалить.Left - Button_Загрузить_С_Диска.Width - 3;

					if (Button_Загрузить_С_Диска.Left != Button_Загрузить_С_Диска_Слева)
					{
						Button_Загрузить_С_Диска.Left = Button_Загрузить_С_Диска_Слева;
					}




					int
					TextBox_Имя_Файла_Ширина =
					Button_Загрузить_С_Диска.Left - TextBox_Имя_Файла.Left - 4;

					if (TextBox_Имя_Файла.Width != TextBox_Имя_Файла_Ширина)
					{
						TextBox_Имя_Файла.Width = TextBox_Имя_Файла_Ширина;
					}




					const
					int
					Расстояние_Между_Label_И_TextBox_Длина_Тела = 6;




					int
					Label_Длина_Тела_Слева =
					(Правая_Граница - Label_Длина_Тела.Width - TextBox_Длина_Тела.Width - Расстояние_Между_Label_И_TextBox_Длина_Тела) / 2;

					if (Label_Длина_Тела.Left != Label_Длина_Тела_Слева)
					{
						Label_Длина_Тела.Left = Label_Длина_Тела_Слева;
					}




					int
					TextBox_Длина_Тела_Слева =
					Label_Длина_Тела.Right + Расстояние_Между_Label_И_TextBox_Длина_Тела;

					if (TextBox_Длина_Тела.Left != TextBox_Длина_Тела_Слева)
					{
						TextBox_Длина_Тела.Left = TextBox_Длина_Тела_Слева;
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
