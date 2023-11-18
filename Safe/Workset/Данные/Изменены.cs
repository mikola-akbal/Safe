namespace
Safe
{
	public
	static
	partial
	class
	Workset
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
					Workset.Данные.Изменяемые.Одинаковые(Workset.Данные.Неизменённые);




					return
					!Одинаковые;
				}
			}
		}
	}
}
