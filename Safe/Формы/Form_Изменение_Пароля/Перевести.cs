namespace
Safe.Формы
{
	public
	partial
	class
	Form_Изменение_Пароля
	{
		public
		void
		Перевести()
		{
			SuspendLayout();

			Text = Перевод.Получить("Изменение пароля");
			Label_Текущий_Пароль.Text = Перевод.Получить("Текущий пароль:");
			Label_Новый_Пароль.Text = Перевод.Получить("Новый пароль:");
			Label_Подтверждение.Text = Перевод.Получить("Подтверждение:");
			Button_Изменить.Text = Перевод.Получить("Изменить");
			Button_Отмена.Text = Перевод.Получить("Отмена");

			ResumeLayout(false);
			PerformLayout();
		}
	}
}
