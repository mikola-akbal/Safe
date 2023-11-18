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
			if (Safe.Workset.Данные.Изменены == false &&
				Safe.Workset.Пароль.Изменён  == false)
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
				Данные:		Safe.Workset.Данные.Изменяемые,
				Пароль:		Safe.Workset.Пароль.Изменяемый
			);




			Safe.Workset.Данные.Неизменённые =
			Safe.Workset.Данные.Изменяемые.Полная_Копия();




			Safe.Workset.Пароль.Неизменённый =
			Safe.Workset.Пароль.Изменяемый.Полная_Копия();
		}
	}
}
