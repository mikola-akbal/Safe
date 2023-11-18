namespace
Safe.Формы
{
	public
	partial
	class
	Form_Главная
	{
		private
		void
		Отменить_Изменения()
		{
			if (Workset.Данные.Изменены == false &&
				Workset.Пароль.Изменён  == false)
			{
				return;
			}




			var
			Ответ =
			Form_Сообщение.Показать_Диалог
			(
				Родительский_Объект:	this,
				Текст:					"Отменить изменения?",
				Заголовок:				"Подтверждение",
				Кнопки:					Кнопки.OK_Отмена,
				Первая_Иконка:			Properties.Resources.Отменить_Изменения_50,
				Вторая_Иконка:			Properties.Resources.Вопрос_50
			);




			if (Ответ != DialogResult.OK)
			{
				return;
			}




			Workset.Данные.Изменяемые =
			Workset.Данные.Неизменённые.Полная_Копия();




			Workset.Пароль.Изменяемый =
			Workset.Пароль.Неизменённый.Полная_Копия();




			Отобразить();
		}
	}
}
