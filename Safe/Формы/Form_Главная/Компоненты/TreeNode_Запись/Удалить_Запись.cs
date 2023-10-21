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
					Form_Напоминание.Напоминание(this);




					var
					Ответ =
					Form_Сообщение.Показать_Диалог
					(
						Родительский_Объект:	this,
						Текст:					$"Удалить Запись \"{Text}\"?",
						Заголовок:				"Подтверждение",
						Кнопки:					Кнопки.OK_Отмена,
						Первая_Иконка:			Properties.Resources.Удалить_Запись_50,
						Вторая_Иконка:			Properties.Resources.Вопрос_50
					);




					if (Ответ != DialogResult.OK)
					{
						return;
					}




					Safe.Данные.Изменяемые.Удалить_Запись(Id_Записи);

					Remove();
				}
			}
		}
	}
}
