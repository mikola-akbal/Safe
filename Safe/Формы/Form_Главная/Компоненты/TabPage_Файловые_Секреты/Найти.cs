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
			TabPage_Файловые_Секреты
			{
				/// <summary>
				/// Находит и возвращает TabPage_Файловые_Секреты.
				/// Если TabPage_Файловые_Секреты не существует, возвращает null.
				/// </summary>
				public
				static
				TabPage_Файловые_Секреты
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
					TabControl_Главный.TabPage_Файловые_Секреты;
				}
			}
		}
	}
}
