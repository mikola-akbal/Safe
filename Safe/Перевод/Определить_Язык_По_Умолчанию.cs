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

			if (LCID == 1049 || // Russian
				LCID == 2073)   // Russian - Moldova
			{
				Выбранный_Язык =
				Язык.Русский;
			}
			else if (LCID == 2070 ||	// Portuguese - Portugal
					 LCID == 1046)		// Portuguese - Brazil
			{
				Выбранный_Язык =
				Язык.Português;
			}
			else if (LCID == 1058)  // Ukrainian
			{
				Выбранный_Язык =
				Язык.Українська;
			}
			else if (LCID == 1033  ||	// English - United States
					 LCID == 2057  ||	// English - United Kingdom
					 LCID == 3081  ||	// English - Australia
					 LCID == 10249 ||	// English - Belize
					 LCID == 4105  ||	// English - Canada
					 LCID == 9225  ||	// English - Caribbean
					 LCID == 15369 ||	// English - Hong Kong SAR
					 LCID == 16393 ||	// English - India
					 LCID == 14345 ||	// English - Indonesia
					 LCID == 6153  ||	// English - Ireland
					 LCID == 8201  ||	// English - Jamaica
					 LCID == 17417 ||	// English - Malaysia
					 LCID == 5129  ||	// English - New Zealand
					 LCID == 13321 ||	// English - Philippines
					 LCID == 18441 ||	// English - Singapore
					 LCID == 7177  ||	// English - South Africa
					 LCID == 11273 ||	// English - Trinidad
					 LCID == 12297)		// English - Zimbabwe
			{
				Выбранный_Язык =
				Язык.English;
			}
			else
			{
				Выбранный_Язык =
				Язык.English;
			}
		}
	}
}
