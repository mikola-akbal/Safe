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
	}
}
