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
			Panel_Файловый_Секрет
			{
				private
				void
				TextBox_Имя_KeyPress(object sender, KeyPressEventArgs e)
				{
					Form_Напоминание.Напоминание(this);
				}




				private
				void
				TextBox_Имя_Файла_KeyPress(object sender, KeyPressEventArgs e)
				{
					Form_Напоминание.Напоминание(this);
				}




				private
				void
				TextBox_Комментарий_KeyPress(object sender, KeyPressEventArgs e)
				{
					Form_Напоминание.Напоминание(this);
				}
			}
		}
	}
}
