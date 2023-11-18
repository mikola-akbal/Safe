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
		Сохранить()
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
				Текст:					"Сохранить?",
				Заголовок:				"Подтверждение",
				Кнопки:					Кнопки.OK_Отмена,
				Первая_Иконка:			Properties.Resources.Сохранить_50,
				Вторая_Иконка:			Properties.Resources.Вопрос_50
			);




			if (Ответ != DialogResult.OK)
			{
				return;
			}




			Файл.Сохранить
			(
				Данные:		Workset.Данные.Изменяемые,
				Пароль:		Workset.Пароль.Изменяемый
			);




			Workset.Данные.Неизменённые =
			Workset.Данные.Изменяемые.Полная_Копия();




			Workset.Пароль.Неизменённый =
			Workset.Пароль.Изменяемый.Полная_Копия();
		}
	}
}
