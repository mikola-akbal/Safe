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
				Clipboard.Clear();

				return;
			}




			Clipboard.SetText(Текст);




			Отменить_Все_Task_Удаления();

			Создать_Task_Удаления
			(
				Текст,
				Миллисекунды
			);
		}
	}
}
