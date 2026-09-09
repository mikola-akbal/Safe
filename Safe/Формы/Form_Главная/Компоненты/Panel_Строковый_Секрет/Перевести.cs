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
			Panel_Строковый_Секрет
			{
				public
				void
				Перевести()
				{
					SuspendLayout();

					Label_Имя.Text = Перевод.Получить("Имя Строкового Секрета:");
					Label_Значение.Text = Перевод.Получить("Значение Строкового Секрета:");
					Label_Комментарий.Text = Перевод.Получить("Комментарий Строкового Секрета:");

					ResumeLayout(false);
					PerformLayout();
				}
			}
		}
	}
}
