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
				Сгенерировать_Пароль()
				{
					var
					Form_Генерирование_Пароля =
					new
					Form_Генерирование_Пароля(Id_Строкового_Секрета);




					Form_Генерирование_Пароля.ShowDialog();
				}
			}
		}
	}
}
