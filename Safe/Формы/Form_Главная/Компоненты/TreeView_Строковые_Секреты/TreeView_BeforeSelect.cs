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
			TreeView_Строковые_Секреты
			{
				private
				void
				TreeView_BeforeSelect
				(
					object sender,
					TreeViewCancelEventArgs e
				)
				{
					Form_Напоминание.Напоминание(this);
				}
			}
		}
	}
}
