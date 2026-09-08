namespace
Safe.Формы
{
	public
	partial
	class
	Form_Генерирование_Пароля
	{
		public
		void
		Перевести()
		{
			SuspendLayout();

			Text = Перевод.Получить("Генерирование пароля");
			Label_Длина.Text = Перевод.Получить("Длина пароля:");
			GroupBox_Алфавит.Text = Перевод.Получить("Алфавит");
			Button_OK.Text = Перевод.Получить("OK");
			Button_Отмена.Text = Перевод.Получить("Отмена");

			ResumeLayout(false);
			PerformLayout();
		}
	}
}
