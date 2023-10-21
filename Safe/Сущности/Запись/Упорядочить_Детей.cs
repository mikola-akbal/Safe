namespace
Safe.Сущности
{
	public
	partial
	class
	Запись
	{
		/// <summary>
		/// Упорядочивает детей Записи
		/// </summary>
		public
		void
		Упорядочить_Детей()
		{
			Строковые_Секреты.Sort(Порядок_Строковых_Секретов);

			Файловые_Секреты.Sort(Порядок_Файловых_Секретов);
		}




		private
		static
		int
		Порядок_Строковых_Секретов
		(
			Строковый_Секрет Первый,
			Строковый_Секрет Второй
		)
		{
			return
			string.Compare
			(
				strA:				Первый.Имя,
				strB:				Второй.Имя,
				comparisonType:		StringComparison.InvariantCultureIgnoreCase
			);
		}




		private
		static
		int
		Порядок_Файловых_Секретов
		(
			Файловый_Секрет Первый,
			Файловый_Секрет Второй
		)
		{
			return
			string.Compare
			(
				strA:				Первый.Имя,
				strB:				Второй.Имя,
				comparisonType:		StringComparison.InvariantCultureIgnoreCase
			);
		}
	}
}
