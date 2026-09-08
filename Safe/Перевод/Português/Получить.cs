namespace
Safe
{
	public
	static
	partial
	class
	Перевод
	{
		/// <summary>
		/// Português
		/// </summary>
		private
		static
		partial
		class
		Português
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
