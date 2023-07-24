namespace Safe.Формы
{
	public
	partial
	class
	Form_Изменение_Пароля
	{
		private
		void
		Button_Изменить_Click(object sender, EventArgs e)
		{
			Form_Напоминание.Напоминание();




			if (TextBox_Текущий_Пароль.Text != Safe.Пароль.Изменяемый)
			{
				Form_Сообщение.Показать
				(
					Текст:			"Неправильный текущий пароль",
					Заголовок:		"Ошибка",
					Кнопки:			Кнопки.OK,
					Иконка:			Properties.Resources.Ошибка_50
				);




				return;
			}




			if (TextBox_Подтверждение.Text != TextBox_Новый_Пароль.Text)
			{
				Form_Сообщение.Показать
				(
					Текст:			"Новый пароль и подтверждение не совпадают",
					Заголовок:		"Ошибка",
					Кнопки:			Кнопки.OK,
					Иконка:			Properties.Resources.Ошибка_50
				);




				return;
			}




			if (TextBox_Новый_Пароль.Text == Safe.Пароль.Изменяемый)
			{
				Form_Сообщение.Показать
				(
					Текст:			"Новый пароль совпадает с текущим",
					Заголовок:		"Ошибка",
					Кнопки:			Кнопки.OK,
					Иконка:			Properties.Resources.Ошибка_50
				);




				return;
			}




			Safe.Пароль.Изменяемый =
			TextBox_Новый_Пароль.Text.Полная_Копия();




			Close();




			Form_Сообщение.Показать
			(
				Текст:			"Пароль изменён!",
				Заголовок:		"Информация",
				Кнопки:			Кнопки.OK,
				Иконка:			Properties.Resources.Информация_50
			);
		}




		private
		void
		Button_Отмена_Click(object sender, EventArgs e)
		{
			Form_Напоминание.Напоминание();




			Close();
		}
	}
}
