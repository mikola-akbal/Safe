using System.Reflection;




namespace Сейф
{
	public
	static
	partial
	class
	Программа
	{
		private
		static
		Version
		версия =
		null;




		/// <summary>
		/// Версия
		/// </summary>
		public
		static
		Version
		Версия
		{
			get
			{
				if (версия == null)
				{
					версия =
					Assembly.GetExecutingAssembly().GetName().Version;
				}




				return
				версия;
			}
		}
	}
}
