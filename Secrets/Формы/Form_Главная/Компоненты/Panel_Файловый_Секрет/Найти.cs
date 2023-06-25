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
			Panel_Файловый_Секрет
			{
				/// <summary>
				/// Возвращает Panel_Файловый_Секрет.
				/// Если Panel_Файловый_Секрет не существует, возвращает null.
				/// </summary>
				public
				static
				Panel_Файловый_Секрет
				Найти()
				{
					var
					TabPage_Файловые_Секреты =
					Секреты.Формы.Form_Главная.Компоненты.TabPage_Файловые_Секреты.Найти();




					if (TabPage_Файловые_Секреты == null)
					{
						return
						null;
					}




					if (TabPage_Файловые_Секреты.SplitContainer_Файловые_Секреты.Panel2.Controls.Count != 1)
					{
						return
						null;
					}




					var
					Control_0 =
					TabPage_Файловые_Секреты.SplitContainer_Файловые_Секреты.Panel2.Controls[0];




					if ((Control_0 is Panel_Файловый_Секрет) == false)
					{
						return
						null;
					}




					var
					Panel_Файловый_Секрет =
					Control_0 as Panel_Файловый_Секрет;




					return
					Panel_Файловый_Секрет;
				}
			}
		}
	}
}
