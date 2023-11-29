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
				Кнопка_Имя_Выбор_MouseDown(object sender, MouseEventArgs MouseEventArgs)
				{
					if (MouseEventArgs.Button == MouseButtons.Right)
					{
						var
						Вложенный_MouseEventArgs =
						new
						MouseEventArgs
						(
							button:		MouseButtons.Left,
							clicks:		MouseEventArgs.Clicks,
							x:			MouseEventArgs.X,
							y:			MouseEventArgs.Y,
							delta:		MouseEventArgs.Delta
						);




						Кнопка_Имя_Выбор.Вызвать_Mouse_Down(Вложенный_MouseEventArgs);
					}
				}




				private
				void
				Кнопка_Имя_Выбор_MouseUp(object sender, MouseEventArgs MouseEventArgs)
				{
					if (MouseEventArgs.Button == MouseButtons.Right)
					{
						var
						Вложенный_MouseEventArgs =
						new
						MouseEventArgs
						(
							button:		MouseButtons.Left,
							clicks:		MouseEventArgs.Clicks,
							x:			MouseEventArgs.X,
							y:			MouseEventArgs.Y,
							delta:		MouseEventArgs.Delta
						);




						Кнопка_Имя_Выбор.Вызвать_Mouse_Up(Вложенный_MouseEventArgs);
					}




					if (MouseEventArgs.Button == MouseButtons.Left)
					{
						Имя_Выбор
						(
							Фильтр:		null
						);
					}
					else if (MouseEventArgs.Button == MouseButtons.Right)
					{
						string
						Текст =
						TextBox_Имя.Text;

						string
						Фильтр =
						null;

						if (Текст != null)
						{
							if (Текст.Length > 0)
							{
								Фильтр =
								Текст;
							}
						}




						Имя_Выбор
						(
							Фильтр:		Фильтр
						);
					}
				}




				private
				void
				Кнопка_Значение_Выбор_MouseDown(object sender, MouseEventArgs MouseEventArgs)
				{
					if (MouseEventArgs.Button == MouseButtons.Right)
					{
						var
						Вложенный_MouseEventArgs =
						new
						MouseEventArgs
						(
							button:		MouseButtons.Left,
							clicks:		MouseEventArgs.Clicks,
							x:			MouseEventArgs.X,
							y:			MouseEventArgs.Y,
							delta:		MouseEventArgs.Delta
						);




						Кнопка_Значение_Выбор.Вызвать_Mouse_Down(Вложенный_MouseEventArgs);
					}
				}




				private
				void
				Кнопка_Значение_Выбор_MouseUp(object sender, MouseEventArgs MouseEventArgs)
				{
					if (MouseEventArgs.Button == MouseButtons.Right)
					{
						var
						Вложенный_MouseEventArgs =
						new
						MouseEventArgs
						(
							button:		MouseButtons.Left,
							clicks:		MouseEventArgs.Clicks,
							x:			MouseEventArgs.X,
							y:			MouseEventArgs.Y,
							delta:		MouseEventArgs.Delta
						);




						Кнопка_Значение_Выбор.Вызвать_Mouse_Up(Вложенный_MouseEventArgs);
					}




					if (MouseEventArgs.Button == MouseButtons.Left)
					{
						Значение_Выбор
						(
							Фильтр:		null
						);
					}
					else if (MouseEventArgs.Button == MouseButtons.Right)
					{
						string
						Текст =
						TextBox_Значение.Text;

						string
						Фильтр =
						null;

						if (Текст != null)
						{
							if (Текст.Length > 0)
							{
								Фильтр =
								Текст;
							}
						}




						Значение_Выбор
						(
							Фильтр:		Фильтр
						);
					}
				}
			}
		}
	}
}
