namespace
Safe.Формы
{
	public
	partial
	class
	Form_Открыть
	{
		public
		void
		Перевести()
		{
			SuspendLayout();

			Text = Перевод.Получить("Открыть Safe");
			Label_Введите_Пароль.Text = Перевод.Получить("Введите пароль:");
			Button_Открыть.Text = Перевод.Получить("Открыть");
			Button_Отмена.Text = Перевод.Получить("Отмена");

			ResumeLayout(false);
			PerformLayout();
		}
	}
}
