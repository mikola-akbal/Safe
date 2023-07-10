using System;
using System.Windows.Forms;




namespace Safe.Формы
{
	public
	partial
	class
	Form_Главная
	{
		public
		static
		partial
		class
		Компоненты
		{
			public
			partial
			class
			Panel_Строковый_Секрет
			{
				private
				void
				Удалить_Генерирование_Пароля()
				{
					var
					Ответ =
					Form_Сообщение.Показать
					(
						Текст:				"Удалить генерирование пароля?",
						Заголовок:			"Подтверждение",
						Кнопки:				Кнопки.OK_Отмена,
						Первая_Иконка:		Properties.Resources.Удалить_Генерирование_Пароля_50,
						Вторая_Иконка:		Properties.Resources.Вопрос_50
					);




					if (Ответ != DialogResult.OK)
					{
						return;
					}




					var
					Строковый_Секрет =
					Safe.Данные.Изменяемые.Найти_Строковый_Секрет(Id_Строкового_Секрета);




					if (Строковый_Секрет == null)
					{
						throw
						new
						Exception($"Строковый_Секрет == null - так быть не должно. Id_Строкового_Секрета = {Id_Строкового_Секрета}.");
					}




					Строковый_Секрет.Генерирование_Пароля = null;




					Отобразить();
				}
			}
		}
	}
}
