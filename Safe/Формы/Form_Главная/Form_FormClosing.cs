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
		Form_FormClosing(object sender, FormClosingEventArgs FormClosingEventArgs)
		{
			if (Workset.Данные.Изменены == false &&
				Workset.Пароль.Изменён  == false)
			{
				Единственный_Экземпляр = null;

				return;
			}




			var
			Ответ =
			Form_Сообщение.Показать_Диалог
			(
				Родительский_Объект:	this,
				Текст:					Перевод.Получить("Сохранить перед закрытием?"),
				Заголовок:				Перевод.Получить("Вопрос"),
				Кнопки:					Кнопки.Да_Нет_Отмена,
				Первая_Иконка:			Properties.Resources.Сохранить_50,
				Вторая_Иконка:			Properties.Resources.Вопрос_50
			);




			if (Ответ == DialogResult.Cancel)
			{
				FormClosingEventArgs.Cancel = true;

				return;
			}




			if (Ответ == DialogResult.Yes)
			{
				Файл.Сохранить
				(
					Данные:		Workset.Данные.Изменяемые,
					Пароль:		Workset.Пароль.Изменяемый
				);
			}




			Единственный_Экземпляр = null;
		}
	}
}
