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
			Panel_Запись
			{
				private
				void
				Установить_Положения_И_Размеры_Элементов()
				{
					int
					Button_Имя_Вставить_Слева =
					Width - Button_Имя_Вставить.Width - 4;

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
					TextBox_Комментарий_Ширина =
					Width - TextBox_Комментарий.Left - 5;

					if (TextBox_Комментарий.Width != TextBox_Комментарий_Ширина)
					{
						TextBox_Комментарий.Width = TextBox_Комментарий_Ширина;
					}




					Size
					TabControl_Секреты_Размер =
					new Size
					(
						width:		Width - TabControl_Секреты.Left - 3,
						height:		Height - TabControl_Секреты.Top - 4
					);

					if (TabControl_Секреты.Size != TabControl_Секреты_Размер)
					{
						TabControl_Секреты.Size = TabControl_Секреты_Размер;
					}
				}
			}
		}
	}
}
