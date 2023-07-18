namespace Safe.Сущности
{
	public
	partial
	class
	Папка
	{
		/// <summary>
		/// Упорядочивает детей Папки
		/// </summary>
		public
		void
		Упорядочить_Детей()
		{
			Вложенные_Папки.Sort(Порядок_Папок);

			Вложенные_Записи.Sort(Порядок_Записей);
		}




		private
		static
		int
		Порядок_Папок
		(
			Папка Первая,
			Папка Вторая
		)
		{
			return
			string.Compare
			(
				strA:				Первая.Имя,
				strB:				Вторая.Имя,
				comparisonType:		StringComparison.InvariantCultureIgnoreCase
			);
		}




		private
		static
		int
		Порядок_Записей
		(
			Запись Первая,
			Запись Вторая
		)
		{
			return
			string.Compare
			(
				strA:				Первая.Имя,
				strB:				Вторая.Имя,
				comparisonType:		StringComparison.InvariantCultureIgnoreCase
			);
		}
	}
}
