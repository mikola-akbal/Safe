namespace
Safe.Формы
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
			Panel_Файловый_Секрет
			{
				private
				void
				Удалить_Файл()
				{
					var
					Ответ =
					Form_Сообщение.Показать_Диалог
					(
						Родительский_Объект:	this,
						Текст:					"Удалить файл?",
						Заголовок:				"Подтверждение",
						Кнопки:					Кнопки.OK_Отмена,
						Иконка:					Properties.Resources.Вопрос_50
					);




					if (Ответ != DialogResult.OK)
					{
						return;
					}




					var
					Файловый_Секрет =
					Safe.Workset.Данные.Изменяемые.Найти_Файловый_Секрет(Id_Файлового_Секрета);




					if (Файловый_Секрет == null)
					{
						throw
						new
						Exception($"Файловый_Секрет == null - так быть не должно. Id_Файлового_Секрета = {Id_Файлового_Секрета}.");
					}




					Файловый_Секрет.Имя_Файла = String.Empty;

					Файловый_Секрет.Тело_Файла = new byte[0];




					Отобразить();
				}
			}
		}
	}
}
