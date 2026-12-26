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
			TreeNode_Запись
			{
				private
				void
				Удалить_Запись()
				{
					var
					Ответ =
					Form_Сообщение.Показать_Диалог
					(
						Родительский_Объект:	this,
						Текст:					Перевод.Получить("Удалить Запись") + " \"" + Text + "\"?",
						Заголовок:				Перевод.Получить("Подтверждение"),
						Кнопки:					Кнопки.OK_Отмена,
						Первая_Иконка:			Properties.Resources.Удалить_Запись_50,
						Вторая_Иконка:			Properties.Resources.Вопрос_50
					);




					if (Ответ != DialogResult.OK)
					{
						return;
					}




					Workset.Данные.Изменяемые.Удалить_Запись(Id_Записи);

					Remove();
				}
			}
		}
	}
}
