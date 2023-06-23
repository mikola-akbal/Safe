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
			Panel_Запись
			{
				/// <summary>
				/// Возвращает Panel_Запись.
				/// Если Panel_Запись не существует, возвращает null.
				/// </summary>
				public
				static
				Panel_Запись
				Найти()
				{
					var
					Form_Главная =
					Секреты.Формы.Form_Главная.Найти();




					if (Form_Главная == null)
					{
						return
						null;
					}




					if (Form_Главная.SplitContainer_Главный.Panel2.Controls.Count != 1)
					{
						return
						null;
					}




					var
					Control_0 =
					Form_Главная.SplitContainer_Главный.Panel2.Controls[0];




					if ((Control_0 is Panel_Запись) == false)
					{
						return
						null;
					}




					var
					Panel_Запись =
					Control_0 as Panel_Запись;




					return
					Panel_Запись;
				}
			}
		}
	}
}
