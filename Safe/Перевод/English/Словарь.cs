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
		English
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
						словарь = Создать_И_Заполнить();
					}

					return
					словарь;
				}
			}
		}
	}
}
