namespace Safe.Сущности
{
	public
	partial
	class
	Файловый_Секрет
	{
		/// <summary>
		/// Если Файловый Секрет соответствует Фильтру, создаёт и возвращает его полную копию.
		/// Если не соответствует, возвращает null.
		/// </summary>
		public
		Файловый_Секрет
		Фильтр(string Фильтр)
		{
			if (Фильтр == null)
			{
				throw
				new
				ArgumentNullException("Фильтр == null");
			}




			if (Соответствует_Фильтру(Фильтр) == true)
			{
				return
				Полная_Копия();
			}
			// Соответствия нет
			else
			{
				return
				null;
			}
		}
	}
}
