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
			Panel_Строковый_Секрет
			{
				/// <summary>
				/// Возвращает Panel_Строковый_Секрет.
				/// Если Panel_Строковый_Секрет не существует, возвращает null.
				/// </summary>
				public
				static
				Panel_Строковый_Секрет
				Найти()
				{
					var
					TabPage_Строковые_Секреты =
					Секреты.Формы.Form_Главная.Компоненты.TabPage_Строковые_Секреты.Найти();




					if (TabPage_Строковые_Секреты == null)
					{
						return
						null;
					}




					if (TabPage_Строковые_Секреты.SplitContainer_Строковые_Секреты.Panel2.Controls.Count != 1)
					{
						return
						null;
					}




					var
					Control_0 =
					TabPage_Строковые_Секреты.SplitContainer_Строковые_Секреты.Panel2.Controls[0];




					if ((Control_0 is Panel_Строковый_Секрет) == false)
					{
						return
						null;
					}




					var
					Panel_Строковый_Секрет =
					Control_0 as Panel_Строковый_Секрет;




					return
					Panel_Строковый_Секрет;
				}
			}
		}
	}
}
