namespace Safe
{
	/// <summary>
	/// Цвета
	/// </summary>
	public
	static
	class
	Цвета
	{
		/// <summary>
		/// Цвета текста
		/// </summary>
		public
		static
		class
		Текст
		{
			/// <summary>
			/// Цвета неизменённого текста
			/// </summary>
			public
			static
			class
			Неизменённый
			{
				/// <summary>
				/// Цвета неизменённого невыделенного текста
				/// </summary>
				public
				static
				class
				Невыделенный
				{
					/// <summary>
					/// Цвет шрифта неизменённого невыделенного текста
					/// </summary>
					public
					static
					readonly
					Color
					Шрифт =
					SystemColors.WindowText;




					/// <summary>
					/// Цвет фона неизменённого невыделенного текста
					/// </summary>
					public
					static
					readonly
					Color
					Фон =
					SystemColors.Window;
				}




				/// <summary>
				/// Цвета неизменённого выделенного текста
				/// </summary>
				public
				static
				class
				Выделенный
				{
					/// <summary>
					/// Цвет шрифта неизменённого выделенного текста
					/// </summary>
					public
					static
					readonly
					Color
					Шрифт =
					SystemColors.HighlightText;




					/// <summary>
					/// Цвет фона неизменённого выделенного текста
					/// </summary>
					public
					static
					readonly
					Color
					Фон =
					SystemColors.Highlight;
				}
			}




			/// <summary>
			/// Цвета изменённого текста
			/// </summary>
			public
			static
			class
			Изменённый
			{
				/// <summary>
				/// Цвета изменённого невыделенного текста
				/// </summary>
				public
				static
				class
				Невыделенный
				{
					/// <summary>
					/// Цвет шрифта изменённого невыделенного текста
					/// </summary>
					public
					static
					readonly
					Color
					Шрифт =
					Color.Green;




					/// <summary>
					/// Цвет фона изменённого невыделенного текста
					/// </summary>
					public
					static
					readonly
					Color
					Фон =
					SystemColors.Window;
				}




				/// <summary>
				/// Цвета изменённого выделенного текста
				/// </summary>
				public
				static
				class
				Выделенный
				{
					/// <summary>
					/// Цвет шрифта изменённого выделенного текста
					/// </summary>
					public
					static
					readonly
					Color
					Шрифт =
					Color.Green;




					/// <summary>
					/// Цвет фона изменённого выделенного текста
					/// </summary>
					public
					static
					readonly
					Color
					Фон =
					SystemColors.Highlight;
				}
			}
		}
	}
}
