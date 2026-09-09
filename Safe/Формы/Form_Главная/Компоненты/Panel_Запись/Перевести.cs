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
			Panel_Запись
			{
				public
				void
				Перевести()
				{
					SuspendLayout();

					Label_Имя.Text = Перевод.Получить("Имя Записи:");
					Label_Комментарий.Text = Перевод.Получить("Комментарий Записи:");

					TabControl_Секреты.Перевести();

					ResumeLayout(false);
					PerformLayout();
				}
			}
		}
	}
}
