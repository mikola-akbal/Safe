using System.Windows.Forms;




namespace Safe.Формы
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
			if (Safe.Данные.Изменены == false &&
				Safe.Пароль.Изменён  == false)
			{
				return;
			}




			var
			Ответ =
			Form_Сообщение.Показать
			(
				Текст:				"Сохранить?",
				Заголовок:			"Подтверждение",
				Кнопки:				Кнопки.OK_Отмена,
				Первая_Иконка:		Properties.Resources.Сохранить_50,
				Вторая_Иконка:		Properties.Resources.Вопрос_50
			);




			if (Ответ != DialogResult.OK)
			{
				return;
			}




			Файл.Сохранить
			(
				Данные:		Safe.Данные.Изменяемые,
				Пароль:		Safe.Пароль.Изменяемый
			);




			Safe.Данные.Неизменённые =
			Safe.Данные.Изменяемые.Полная_Копия();




			Safe.Пароль.Неизменённый =
			Safe.Пароль.Изменяемый.Полная_Копия();
		}
	}
}
