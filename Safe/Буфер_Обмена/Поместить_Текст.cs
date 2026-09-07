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
		/// Помещает текст в Буфер Обмена
		/// </summary>
		public
		static
		void
		Поместить_Текст(string Текст)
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
		}
	}
}
