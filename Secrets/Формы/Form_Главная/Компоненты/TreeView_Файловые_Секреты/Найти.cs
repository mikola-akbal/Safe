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
			TreeView_Файловые_Секреты
			{
				/// <summary>
				/// Возвращает TreeView_Файловые_Секреты.
				/// Если TreeView_Файловые_Секреты не существует, возвращает null.
				/// </summary>
				public
				static
				TreeView_Файловые_Секреты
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




					return
					TabPage_Файловые_Секреты.TreeView_Файловые_Секреты;
				}
			}
		}
	}
}
