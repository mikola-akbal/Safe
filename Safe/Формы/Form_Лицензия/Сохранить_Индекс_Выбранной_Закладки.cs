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
		Сохранить_Индекс_Выбранной_Закладки()
		{
			Настройки.Сохранить_Int32
			(
				Относительный_Путь:		"License.SelectedIndex",
				Значение:				TabControl_Лицензия.SelectedIndex
			);
		}
	}
}
