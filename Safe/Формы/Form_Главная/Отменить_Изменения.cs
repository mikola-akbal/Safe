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
		Отменить_Изменения()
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
				Текст:				"Отменить изменения?",
				Заголовок:			"Подтверждение",
				Кнопки:				Кнопки.OK_Отмена,
				Первая_Иконка:		Properties.Resources.Отменить_Изменения_50,
				Вторая_Иконка:		Properties.Resources.Вопрос_50
			);




			if (Ответ != DialogResult.OK)
			{
				return;
			}




			Safe.Данные.Изменяемые =
			Safe.Данные.Неизменённые.Полная_Копия();




			Safe.Пароль.Изменяемый =
			Safe.Пароль.Неизменённый.Полная_Копия();




			Отобразить();
		}
	}
}
