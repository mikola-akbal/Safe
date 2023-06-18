using System.Drawing;




namespace Секреты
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
				Color.White;




				/// <summary>
				/// Цвет фона выбранного TreeNode
				/// </summary>
				public
				static
				readonly
				Color
				Фон =
				Color.FromArgb
				(
					red:	0x00,
					green:	0x78,
					blue:	0xD7
				);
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
				Color.Black;




				/// <summary>
				/// Цвет фона невыбранного TreeNode
				/// </summary>
				public
				static
				readonly
				Color
				Фон =
				Color.Transparent;
			}
		}
	}
}
