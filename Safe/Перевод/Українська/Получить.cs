namespace
Safe
{
	public
	static
	partial
	class
	Перевод
	{
		private
		static
		partial
		class
		Українська
		{
			public
			static
			string
			Получить(string Русский)
			{
				string
				Перевод;

				bool
				Результат_Перевода =
				Словарь.TryGetValue
				(
					key:	Русский,
					value:	out Перевод
				);

				if (Результат_Перевода == true)
				{
					return
					Перевод;
				}
				else
				{
					return
					Русский;
				}
			}
		}
	}
}
