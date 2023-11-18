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
			if (Safe.Workset.Данные.Изменены == false &&
				Safe.Workset.Пароль.Изменён  == false)
			{
				Единственный_Экземпляр = null;

				return;
			}




			var
			Ответ =
			Form_Сообщение.Показать_Диалог
			(
				Родительский_Объект:	this,
				Текст:					"Сохранить перед закрытием?",
				Заголовок:				"Вопрос",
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
					Данные:		Safe.Workset.Данные.Изменяемые,
					Пароль:		Safe.Workset.Пароль.Изменяемый
				);
			}




			Единственный_Экземпляр = null;
		}
	}
}
