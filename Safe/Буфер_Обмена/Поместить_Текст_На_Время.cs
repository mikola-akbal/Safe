using Safe.Формы;
using Потоки;
using Утилиты;




namespace
Safe
{
	public
	static
	partial
	class
	Буфер_Обмена
	{
		/// <summary>
		/// Помещает текст в Буфер Обмена на время
		/// </summary>
		public
		static
		void
		Поместить_Текст_На_Время
		(
			string Текст,
			Int32 Миллисекунды
		)
		{
			if
			(
				Текст == null ||
				Текст == String.Empty
			)
			{
				Буфер_Обмена.Очистить();

				return;
			}




			Буфер_Обмена.Установить_Текст(Текст);




			Task_Удаления.Отменить_Все();

			Task_Удаления.Создать
			(
				Текст,
				Миллисекунды
			);
		}
	}
}
