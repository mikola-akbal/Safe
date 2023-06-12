namespace Секреты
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
				Секреты.Данные.Изменяемые.Одинаковые(Секреты.Данные.Неизменённые);




				return
				!Одинаковые;
			}
		}
	}
}
