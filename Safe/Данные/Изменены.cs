namespace Safe
{
	public
	static
	partial
	class
	Данные
	{
		/// <summary>
		/// Возвращает bool - изменены ли Данные
		/// </summary>
		public
		static
		bool
		Изменены
		{
			get
			{
				bool
				Одинаковые =
				Safe.Данные.Изменяемые.Одинаковые(Safe.Данные.Неизменённые);




				return
				!Одинаковые;
			}
		}
	}
}
