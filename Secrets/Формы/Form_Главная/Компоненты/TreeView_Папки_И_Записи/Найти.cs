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
			TreeView_Папки_И_Записи
			{
				/// <summary>
				/// Возвращает TreeView_Папки_И_Записи.
				/// Если TreeView_Папки_И_Записи не существует, возвращает null.
				/// </summary>
				public
				static
				TreeView_Папки_И_Записи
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




					return
					Form_Главная.TreeView_Папки_И_Записи;
				}
			}
		}
	}
}
