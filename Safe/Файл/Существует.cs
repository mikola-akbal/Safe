namespace Safe
{
	public
	static
	partial
	class
	Файл
	{
		/// <summary>
		/// Возвращает bool - существует ли Файл?
		/// </summary>
		public
		static
		bool
		Существует
		{
			get
			{
				return
				File.Exists(Путь);
			}
		}
	}
}
