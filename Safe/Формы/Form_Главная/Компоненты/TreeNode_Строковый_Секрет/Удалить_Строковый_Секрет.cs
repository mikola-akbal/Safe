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
			TreeNode_Строковый_Секрет
			{
				private
				void
				Удалить_Строковый_Секрет()
				{
					var
					Ответ =
					Form_Сообщение.Показать_Диалог
					(
						Родительский_Объект:	this,
						Текст:					Перевод.Получить("Удалить Строковый Секрет") + " \"" + Text + "\"?",
						Заголовок:				Перевод.Получить("Подтверждение"),
						Кнопки:					Кнопки.OK_Отмена,
						Первая_Иконка:			Properties.Resources.Удалить_Строковый_Секрет_50,
						Вторая_Иконка:			Properties.Resources.Вопрос_50
					);




					if (Ответ != DialogResult.OK)
					{
						return;
					}




					Workset.Данные.Изменяемые.Удалить_Строковый_Секрет(Id_Строкового_Секрета);

					Remove();




					TabPage_Строковые_Секреты.Найти()?.Отобразить();
				}
			}
		}
	}
}
