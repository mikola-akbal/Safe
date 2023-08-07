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
			Panel_Запись
			{
				private
				void
				Button_Имя_Копировать_Click(object sender, EventArgs e)
				{
					Form_Напоминание.Напоминание(this);




					string
					Имя =
					TextBox_Имя.Text;




					if (Имя == null ||
						Имя == String.Empty)
					{
						Clipboard.Clear();

						return;
					}




					Clipboard.SetText(Имя);
				}




				private
				void
				Button_Имя_Вставить_Click(object sender, EventArgs e)
				{
					Form_Напоминание.Напоминание(this);




					if (Clipboard.ContainsText())
					{
						string
						Текст =
						Clipboard.GetText(format: TextDataFormat.UnicodeText);




						TextBox_Имя.Text = Текст;
					}
				}
			}
		}
	}
}
