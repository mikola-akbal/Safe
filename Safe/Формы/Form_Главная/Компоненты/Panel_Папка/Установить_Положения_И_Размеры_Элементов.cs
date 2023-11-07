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
			Panel_Папка
			{
				private
				void
				Установить_Положения_И_Размеры_Элементов()
				{
					int
					TextBox_Имя_Ширина =
					Width - TextBox_Имя.Left - 5;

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
				}
			}
		}
	}
}
