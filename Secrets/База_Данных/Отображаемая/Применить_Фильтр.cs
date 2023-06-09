namespace Секреты
{
	public
	static
	partial
	class
	База_Данных
	{
		public
		static
		partial
		class
		Отображаемая
		{
			/// <summary>
			/// Полностью заменяет Отображаемую Базу Данных на соответствующую Фильтру
			/// </summary>
			public
			static
			void
			Применить_Фильтр(string Фильтр)
			{
				Отображаемая.Данные =
				Изменяемая.Данные.Фильтр(Фильтр);
			}
		}
	}
}
