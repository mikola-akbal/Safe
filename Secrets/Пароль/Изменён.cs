namespace Секреты
{
	public
	static
	partial
	class
	Пароль
	{
		/// <summary>
		/// Возвращает bool - изменён ли Пароль
		/// </summary>
		public
		static
		bool
		Изменён
		{
			get
			{
				return
				Пароль.Изменяемый != Пароль.Неизменённый;
			}
		}
	}
}
