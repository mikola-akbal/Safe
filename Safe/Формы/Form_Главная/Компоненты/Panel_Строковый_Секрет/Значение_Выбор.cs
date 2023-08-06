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
				Значение_Выбор()
				{
					var
					Строковый_Секрет =
					Safe.Данные.Изменяемые.Найти_Строковый_Секрет(Id_Строкового_Секрета);




					if (Строковый_Секрет == null)
					{
						throw
						new
						Exception($"Строковый_Секрет == null - так быть не должно. Id_Строкового_Секрета = {Id_Строкового_Секрета}.");
					}




					bool
					Встречается_Пароль =
					Строковый_Секрет.Имя.IndexOf
					(
						value:				"Пароль",
						comparisonType:		StringComparison.InvariantCultureIgnoreCase
					) >= 0;




					bool
					Встречается_Password =
					Строковый_Секрет.Имя.IndexOf
					(
						value:				"Password",
						comparisonType:		StringComparison.InvariantCultureIgnoreCase
					) >= 0;




					bool
					Встречается_CVC =
					Строковый_Секрет.Имя.IndexOf
					(
						value:				"CVC",
						comparisonType:		StringComparison.InvariantCultureIgnoreCase
					) >= 0;




					if
					(
						Встречается_Пароль ||
						Встречается_Password ||
						Встречается_CVC
					)
					{
						return;
					}




					var
					Словарь =
					Safe.Данные.Изменяемые.Получить_Значения_Строковых_Секретов(Строковый_Секрет.Имя);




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
						Список_Вхождений:		Список_Вхождений,

						Обработчик_Выбора:		delegate (string Выбранная_Строка)
												{
													TextBox_Значение.Text = Выбранная_Строка;
												},

						Угол:					Формы.Form_Список_Вхождений.Угол.Правый_Верхний,

						Положение:				PointToScreen
												(
													new Point
													(
														x:		Button_Значение_Выбор.Right - 1,
														y:		Button_Значение_Выбор.Bottom
													)
												)
					);




					Form_Список_Вхождений.Show();
				}
			}
		}
	}
}
