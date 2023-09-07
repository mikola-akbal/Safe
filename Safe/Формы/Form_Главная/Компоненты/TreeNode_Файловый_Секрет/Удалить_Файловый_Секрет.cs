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
			TreeNode_Файловый_Секрет
			{
				private
				void
				Удалить_Файловый_Секрет()
				{
					Form_Напоминание.Напоминание(this);




					var
					Ответ =
					Form_Сообщение.Показать_Диалог
					(
						Родительский_Объект:	this,
						Текст:					$"Удалить Файловый Секрет \"{Text}\"?",
						Заголовок:				"Подтверждение",
						Кнопки:					Кнопки.OK_Отмена,
						Первая_Иконка:			Properties.Resources.Удалить_Файловый_Секрет_50,
						Вторая_Иконка:			Properties.Resources.Вопрос_50
					);




					if (Ответ != DialogResult.OK)
					{
						return;
					}




					Safe.Данные.Изменяемые.Удалить_Файловый_Секрет(Id_Файлового_Секрета);

					Remove();




					TabPage_Файловые_Секреты.Найти()?.Отобразить();
				}
			}
		}
	}
}
