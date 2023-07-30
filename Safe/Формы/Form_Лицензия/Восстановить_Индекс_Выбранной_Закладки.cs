using Утилиты;




namespace Safe.Формы
{
	public
	partial
	class
	Form_Лицензия
	{
		private
		void
		Восстановить_Индекс_Выбранной_Закладки()
		{
			Int32?
			Индекс_Выбранной_Закладки =
			Настройки.Прочитать_Int32
			(
				Относительный_Путь:		"License.SelectedIndex"
			);




			if (Индекс_Выбранной_Закладки != null)
			{
				TabControl_Лицензия.SelectedIndex =
				(Int32)Индекс_Выбранной_Закладки;
			}
		}
	}
}
