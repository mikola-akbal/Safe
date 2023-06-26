using System.IO;




namespace Сейф
{
	public
	static
	partial
	class
	Хранилище
	{
		/// <summary>
		/// Возвращает bool - существует ли Хранилище?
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
