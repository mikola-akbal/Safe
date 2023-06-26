namespace Сейф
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
				Сейф.Данные.Изменяемые.Одинаковые(Сейф.Данные.Неизменённые);




				return
				!Одинаковые;
			}
		}
	}
}
