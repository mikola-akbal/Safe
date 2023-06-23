namespace Секреты.Формы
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
			TabControl_Главный
			{
				/// <summary>
				/// Возвращает TabControl_Главный.
				/// Если TabControl_Главный не существует, возвращает null.
				/// </summary>
				public
				static
				TabControl_Главный
				Найти()
				{
					var
					Panel_Запись =
					Секреты.Формы.Form_Главная.Компоненты.Panel_Запись.Найти();




					if (Panel_Запись == null)
					{
						return
						null;
					}




					return
					Panel_Запись.TabControl_Главный;
				}
			}
		}
	}
}
