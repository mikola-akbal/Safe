using System;
using System.IO;
using System.Reflection;




namespace Секреты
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
		Поле_Версии;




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
				if (Поле_Версии == null)
				{
					Поле_Версии = Assembly.GetExecutingAssembly().GetName().Version;
				}

				return Поле_Версии;
			}
		}
	}
}
