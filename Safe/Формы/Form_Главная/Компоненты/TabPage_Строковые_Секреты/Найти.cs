namespace Сейф.Формы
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
			TabPage_Строковые_Секреты
			{
				/// <summary>
				/// Находит и возвращает TabPage_Строковые_Секреты.
				/// Если TabPage_Строковые_Секреты не существует, возвращает null.
				/// </summary>
				public
				static
				TabPage_Строковые_Секреты
				Найти()
				{
					var
					TabControl_Главный =
					Сейф.Формы.Form_Главная.Компоненты.TabControl_Главный.Найти();




					if (TabControl_Главный == null)
					{
						return
						null;
					}




					return
					TabControl_Главный.TabPage_Строковые_Секреты;
				}
			}
		}
	}
}
