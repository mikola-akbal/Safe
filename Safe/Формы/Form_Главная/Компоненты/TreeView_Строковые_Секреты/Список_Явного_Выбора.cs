namespace
Safe.Формы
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
				private
				static
				List<string>
				список_явного_выбора =
				null;




				/// <summary>
				/// Список явного выбора Строковых Секретов
				/// </summary>
				/// 
				/// <remarks>
				/// TreeNode может выбираться и вследствие исчезновения выбранного TreeNode
				/// в результате применения фильтра. В этом случае выбранным становится другой TreeNode.
				/// Но это нельзя считать явным выбором. Этот выбор - побочный.
				/// 
				/// Явный выбор - это мышью или клавиатурой.
				/// </remarks>
				private
				static
				List<string>
				Список_Явного_Выбора
				{
					get
					{
						if (список_явного_выбора == null)
						{
							список_явного_выбора =
							new
							List<string>();
						}




						return
						список_явного_выбора;
					}
				}




				private
				static
				void
				Поместить_В_Список_Явного_Выбора(string Имя_Строкового_Секрета)
				{
					while (Список_Явного_Выбора.Remove(Имя_Строкового_Секрета) == true);




					Список_Явного_Выбора.Insert
					(
						index:		0,
						item:		Имя_Строкового_Секрета
					);
				}
			}
		}
	}
}
