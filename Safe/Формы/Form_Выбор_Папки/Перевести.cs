namespace
Safe.Формы
{
	public
	partial
	class
	Form_Выбор_Папки
	{
		public
		void
		Перевести()
		{
			SuspendLayout();

			Text = Перевод.Получить("Выберите Папку");
			Button_OK.Text = Перевод.Получить("OK");
			Button_Отмена.Text = Перевод.Получить("Отмена");

			ResumeLayout(false);
			PerformLayout();
		}
	}
}
