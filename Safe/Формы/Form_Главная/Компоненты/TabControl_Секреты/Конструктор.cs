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
				public
				TabControl_Секреты(Guid Id_Записи)
				{
					this.Id_Записи = Id_Записи;




					TabPage_Строковые_Секреты = new TabPage_Строковые_Секреты(Id_Записи);

					TabPage_Файловые_Секреты = new TabPage_Файловые_Секреты(Id_Записи);




					SuspendLayout();




					SelectedIndex = Выбранная_Закладка;

					SelectedIndexChanged += new EventHandler(TabControl_SelectedIndexChanged);

					Selecting += new TabControlCancelEventHandler(TabControl_Selecting);




					int
					TabIndex = 0;




					TabPage_Строковые_Секреты.TabIndex = TabIndex++;

					TabPage_Файловые_Секреты.TabIndex = TabIndex++;




					Controls.Add(TabPage_Строковые_Секреты);

					Controls.Add(TabPage_Файловые_Секреты);




					ResumeLayout();
				}
			}
		}
	}
}
