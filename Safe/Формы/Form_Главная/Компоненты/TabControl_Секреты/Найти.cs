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
			TabControl_Секреты
			{
				/// <summary>
				/// Возвращает TabControl_Секреты.
				/// Если TabControl_Секреты не существует, возвращает null.
				/// </summary>
				public
				static
				TabControl_Секреты
				Найти()
				{
					var
					Panel_Запись =
					Сейф.Формы.Form_Главная.Компоненты.Panel_Запись.Найти();




					if (Panel_Запись == null)
					{
						return
						null;
					}




					return
					Panel_Запись.TabControl_Секреты;
				}
			}
		}
	}
}
