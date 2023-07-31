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
				Имя_Выбор()
				{
					var
					Словарь =
					Safe.Данные.Изменяемые.Получить_Имена_Строковых_Секретов();




					var
					Список_Вхождений =
					Словарь.В_Список_Вхождений();




					if (Список_Вхождений.Count == 0)
					{
						return;
					}




					var
					Form_Список_Вхождений =
					new Form_Список_Вхождений
					(
						Список_Вхождений:	Список_Вхождений,
						Top:				Button_Имя_Выбор.PointToScreen(Button_Имя_Выбор.Bottom),
						Right:				Список_Вхождений,
					);




					Form_Список_Вхождений.Show();




					//var
					//Контекстное_Меню =
					//new ContextMenuStrip();




					foreach (string Имя in Список)
					{
						var
						Пункт_Меню =
						new ToolStripMenuItem();

						Пункт_Меню.Text = Имя;

						Пункт_Меню.Click += delegate (object sender, EventArgs e) { TextBox_Имя.Text = Имя; };

						Контекстное_Меню.Items.Add(Пункт_Меню);
					}




					Контекстное_Меню.Font = Font;

					Контекстное_Меню.ShowImageMargin = false;




					Контекстное_Меню.Show
					(
						control:	Button_Имя_Выбор,
						position:	new Point
										(
											x: (-1) * Контекстное_Меню.Width + Button_Имя_Выбор.Width - 1,
											y: Button_Имя_Выбор.Height
										)
					);
				}
			}
		}
	}
}
