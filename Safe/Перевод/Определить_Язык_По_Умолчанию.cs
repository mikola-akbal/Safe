using System.Globalization;




namespace
Safe
{
	public
	static
	partial
	class
	Перевод
	{
		/// <summary>
		/// Определяет язык перевода по умолчанию на основе настроек системы
		/// </summary>
		public
		static
		void
		Определить_Язык_По_Умолчанию()
		{
			int
			LCID =
			CultureInfo.InstalledUICulture.LCID;

			if (LCID == 2070 || // Portuguese - Portugal
				LCID == 1046) // Portuguese - Brazil
			{
				Выбранный_Язык =
				Язык.Português;
			}
			else if (LCID == 1058) // Ukrainian
			{
				Выбранный_Язык =
				Язык.Українська;
			}
			else
			{
				Выбранный_Язык =
				Язык.Русский;
			}
		}
	}
}
