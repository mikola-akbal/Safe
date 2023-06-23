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
			TreeView_Строковые_Секреты
			{
				/// <summary>
				/// Возвращает TreeView_Строковые_Секреты.
				/// Если TreeView_Строковые_Секреты не существует, возвращает null.
				/// </summary>
				public
				static
				TreeView_Строковые_Секреты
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




					return
					TabPage_Строковые_Секреты.TreeView_Строковые_Секреты;
				}
			}
		}
	}
}
