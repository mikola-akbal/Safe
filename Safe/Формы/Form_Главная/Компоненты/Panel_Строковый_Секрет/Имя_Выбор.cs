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
				Имя_Выбор()
				{
					var
					Словарь =
					Workset.Данные.Изменяемые.Получить_Имена_Строковых_Секретов();




					var
					Список_Вхождений =
					Словарь.В_Список_Вхождений();




					if (Список_Вхождений.Count == 0)
					{
						return;
					}




					var
					Form_Список_Вхождений =
					new
					Form_Список_Вхождений
					(
						Список_Вхождений:		Список_Вхождений,

						Обработчик_Выбора:		delegate (string Выбранная_Строка)
												{
													TextBox_Имя.Text = Выбранная_Строка;
												},

						Угол:					Формы.Form_Список_Вхождений.Угол.Правый_Верхний,

						Положение:				PointToScreen
												(
													new
													Point
													(
														x:		Кнопка_Имя_Выбор.Right - 1,
														y:		Кнопка_Имя_Выбор.Bottom
													)
												)
					);




					Form_Список_Вхождений.Show();
				}
			}
		}
	}
}
