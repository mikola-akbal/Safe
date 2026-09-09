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
			Panel_Папка
			{
				public
				void
				Перевести()
				{
					SuspendLayout();

					Label_Имя.Text = Перевод.Получить("Имя Папки:");
					Label_Комментарий.Text = Перевод.Получить("Комментарий Папки:");

					ResumeLayout(false);
					PerformLayout();
				}
			}
		}
	}
}
