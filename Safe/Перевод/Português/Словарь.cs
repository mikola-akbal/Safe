using System.Collections.Concurrent;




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
		Português
		{
			private
			static
			ConcurrentDictionary<string, string> словарь =
			null;




			private
			static
			ConcurrentDictionary<string, string> Словарь
			{
				get
				{
					if (словарь == null)
					{
						словарь =
						new
						ConcurrentDictionary<string, string>
						(
							concurrencyLevel: -1,
							capacity: 1000
						);




						Заполнить();
					}

					return
					словарь;
				}
			}
		}
	}
}
