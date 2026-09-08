using Криптография;




namespace
Safe.Формы
{
	public
	partial
	class
	Form_Открыть
	{
		private
		void
		Button_Открыть_Click(object sender, EventArgs e)
		{
			string
			Пароль =
			TextBox_Пароль.Text;




			Сущности.Данные
			Данные;

			try
			{
				Данные =
				Файл.Прочитать(Пароль);
			}
			catch (Хэш_Дешифрованных_Данных_Не_Равен_Подтверждению)
			{
				Form_Сообщение.Показать_Диалог
				(
					Родительский_Объект:	this,
					Текст:					"Неправильный пароль!",
					Заголовок:				"Ошибка",
					Кнопки:					Кнопки.OK,
					Иконка:					Properties.Resources.Ошибка_50
				);




				TextBox_Пароль.Text = String.Empty;

				TextBox_Пароль.Focus();




				return;
			}




			Workset.Данные.Неизменённые = Данные;

			Workset.Данные.Изменяемые = Данные.Полная_Копия();

			Workset.Пароль.Неизменённый = Пароль;

			Workset.Пароль.Изменяемый = Пароль.Полная_Копия();




			Закрыть_Приложение_При_Закрытии_Формы = false;

			Close();




			var
			Form_Главная =
			new
			Form_Главная();




			Form_Главная.Show();
		}




		private
		void
		Button_Отмена_Click(object sender, EventArgs e)
		{
			Close();
		}




		private
		void
		Button_О_Программе_Click(object sender, EventArgs e)
		{
			var
			Form_О_Программе =
			new
			Form_О_Программе();




			Form_О_Программе.ShowDialog();
		}




		private
		void
		Button_Language_Click(object sender, EventArgs e)
		{
			var
			Form_Выбрать_Язык =
			new
			Form_Выбрать_Язык();




			Form_Выбрать_Язык.ShowDialog();
		}
	}
}
