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
			TabControl_Секреты
			{
				private
				void
				TabControl_Selecting(object sender, TabControlCancelEventArgs e)
				{
					Form_Напоминание.Напоминание(this);
				}
			}
		}
	}
}
