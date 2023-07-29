namespace Safe
{
	public
	static
	partial
	class
	Лицензия
	{
		private
		static
		bool?
		действительна =
		null;




		/// <summary>
		/// Возвращает bool - действительна ли Лицензия для этого компьютера
		/// </summary>
		public
		static
		bool
		Действительна
		{
			get
			{
				if (действительна == null)
				{
					действительна =
					Определить_Действительность();
				}




				return
				(bool)действительна;
			}
		}
	}
}
