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
			TabControl_Секреты
			{
				private
				void
				TabControl_SelectedIndexChanged(object sender, EventArgs e)
				{
					Индекс_Выбранной_Закладки =
					SelectedIndex;
				}




				/// <summary>
				/// Индекс закладки, выбранной в TabControl "Секреты"
				/// </summary>
				public
				static
				int
				Индекс_Выбранной_Закладки
				{ get; set; } =
				0;
			}
		}
	}
}
