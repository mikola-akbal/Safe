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
					Safe.Workset.Данные.Изменяемые.Одинаковые(Safe.Workset.Данные.Неизменённые);




					return
					!Одинаковые;
				}
			}
		}
	}
}
