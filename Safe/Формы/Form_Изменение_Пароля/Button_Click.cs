namespace
Safe.Формы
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
			if (TextBox_Текущий_Пароль.Text != Safe.Workset.Пароль.Изменяемый)
			{
				Form_Сообщение.Показать_Диалог
				(
					Родительский_Объект:	this,
					Текст:					"Неправильный текущий пароль",
					Заголовок:				"Ошибка",
					Кнопки:					Кнопки.OK,
					Иконка:					Properties.Resources.Ошибка_50
				);




				return;
			}




			if (TextBox_Подтверждение.Text != TextBox_Новый_Пароль.Text)
			{
				Form_Сообщение.Показать_Диалог
				(
					Родительский_Объект:	this,
					Текст:					"Новый пароль и подтверждение не совпадают",
					Заголовок:				"Ошибка",
					Кнопки:					Кнопки.OK,
					Иконка:					Properties.Resources.Ошибка_50
				);




				return;
			}




			if (TextBox_Новый_Пароль.Text == Safe.Workset.Пароль.Изменяемый)
			{
				Form_Сообщение.Показать_Диалог
				(
					Родительский_Объект:	this,
					Текст:					"Новый пароль совпадает с текущим",
					Заголовок:				"Ошибка",
					Кнопки:					Кнопки.OK,
					Иконка:					Properties.Resources.Ошибка_50
				);




				return;
			}




			Safe.Workset.Пароль.Изменяемый =
			TextBox_Новый_Пароль.Text.Полная_Копия();




			Form_Сообщение.Показать_Диалог
			(
				Родительский_Объект:	this,
				Текст:					"Пароль изменён!",
				Заголовок:				"Информация",
				Кнопки:					Кнопки.OK,
				Иконка:					Properties.Resources.Информация_50
			);




			Close();
		}




		private
		void
		Button_Отмена_Click(object sender, EventArgs e)
		{
			Close();
		}
	}
}
