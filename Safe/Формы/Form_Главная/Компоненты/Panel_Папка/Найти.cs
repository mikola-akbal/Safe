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
			Panel_Папка
			{
				/// <summary>
				/// Возвращает Panel_Папка.
				/// Если Panel_Папка не существует, возвращает null.
				/// </summary>
				public
				static
				Panel_Папка
				Найти()
				{
					var
					Form_Главная =
					Safe.Формы.Form_Главная.Найти();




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




					if ((Control_0 is Panel_Папка) == false)
					{
						return
						null;
					}




					var
					Panel_Папка =
					Control_0 as Panel_Папка;




					return
					Panel_Папка;
				}
			}
		}
	}
}
