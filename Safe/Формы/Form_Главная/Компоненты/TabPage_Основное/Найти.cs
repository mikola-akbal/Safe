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
			TabPage_Основное
			{
				/// <summary>
				/// Находит и возвращает TabPage_Основное.
				/// Если TabPage_Основное не существует, возвращает null.
				/// </summary>
				public
				static
				TabPage_Основное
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
					TabControl_Главный.TabPage_Основное;
				}
			}
		}
	}
}
