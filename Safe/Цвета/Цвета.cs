namespace
Safe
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
		/// Цвета TreeNode
		/// </summary>
		public
		static
		class
		TreeNode
		{
			/// <summary>
			/// Цвета выбранного TreeNode
			/// </summary>
			public
			static
			class
			Выбранный
			{
				/// <summary>
				/// Цвет текста выбранного TreeNode
				/// </summary>
				public
				static
				readonly
				Color
				Текст =
				SystemColors.HighlightText;




				/// <summary>
				/// Цвет фона выбранного TreeNode
				/// </summary>
				public
				static
				readonly
				Color
				Фон =
				SystemColors.Highlight;
			}




			/// <summary>
			/// Цвета невыбранного TreeNode
			/// </summary>
			public
			static
			class
			Невыбранный
			{
				/// <summary>
				/// Цвет текста невыбранного TreeNode
				/// </summary>
				public
				static
				readonly
				Color
				Текст =
				SystemColors.WindowText;




				/// <summary>
				/// Цвет фона невыбранного TreeNode
				/// </summary>
				public
				static
				readonly
				Color
				Фон =
				SystemColors.Window;
			}
		}




		/// <summary>
		/// Цвета TextBox
		/// </summary>
		public
		static
		class
		TextBox
		{
			/// <summary>
			/// Цвета изменённого TextBox
			/// </summary>
			public
			static
			class
			Изменённый
			{
				/// <summary>
				/// Цвет текста изменённого TextBox
				/// </summary>
				public
				static
				readonly
				Color
				Текст =
				SystemColors.WindowText;




				/// <summary>
				/// Цвет фона изменённого TextBox
				/// </summary>
				public
				static
				readonly
				Color
				Фон =
				Color.FromArgb
				(
					red:	255,
					green:	210,
					blue:	210
				);
			}




			/// <summary>
			/// Цвета неизменённого TextBox
			/// </summary>
			public
			static
			class
			Неизменённый
			{
				/// <summary>
				/// Цвет текста неизменённого TextBox
				/// </summary>
				public
				static
				readonly
				Color
				Текст =
				SystemColors.WindowText;




				/// <summary>
				/// Цвет фона неизменённого TextBox
				/// </summary>
				public
				static
				readonly
				Color
				Фон =
				Color.FromArgb
				(
					red:	221,
					green:	255,
					blue:	221
				);
			}
		}




		/// <summary>
		/// Цвета Label
		/// </summary>
		public
		static
		class
		Label
		{
			/// <summary>
			/// Цвета изменённого Label
			/// </summary>
			public
			static
			class
			Изменённый
			{
				/// <summary>
				/// Цвет текста изменённого Label
				/// </summary>
				public
				static
				readonly
				Color
				Текст =
				SystemColors.WindowText;




				/// <summary>
				/// Цвет фона изменённого Label
				/// </summary>
				public
				static
				readonly
				Color
				Фон =
				Color.FromArgb
				(
					red:	255,
					green:	210,
					blue:	210
				);
			}




			/// <summary>
			/// Цвета неизменённого Label
			/// </summary>
			public
			static
			class
			Неизменённый
			{
				/// <summary>
				/// Цвет текста неизменённого Label
				/// </summary>
				public
				static
				readonly
				Color
				Текст =
				SystemColors.WindowText;




				/// <summary>
				/// Цвет фона неизменённого Label
				/// </summary>
				public
				static
				readonly
				Color
				Фон =
				Color.FromArgb
				(
					red:	221,
					green:	255,
					blue:	221
				);
			}
		}
	}
}
