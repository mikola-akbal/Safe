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
				public
				void
				Перевести()
				{
					SuspendLayout();

					Label_Имя.Text = Перевод.Получить("Имя Файлового Секрета:");
					Label_Имя_Файла.Text = Перевод.Получить("Имя Файла:");
					Label_Тело_Файла.Text = Перевод.Получить("[Тело Файла]");
					Label_Комментарий.Text = Перевод.Получить("Комментарий Файлового Секрета:");

					ResumeLayout(false);
					PerformLayout();
				}
			}
		}
	}
}
