namespace Safe.Формы
{
	public
	partial
	class
	Form_Список_Вхождений
	{
		/// <summary>
		/// Устанавливат положение Form "Список Вхождений"
		/// </summary>
		private
		void
		Установить_Положение
		(
			Вид_Положения Вид_Положения,
			Point Положение
		)
		{
			int X;

			int Y;




			switch (Вид_Положения)
			{
				case Вид_Положения.Left_Top:
					{
						X = (int)Left;

						break;
					}
			}




			if (Left != null && Right == null)
			{
				X = (int)Left;
			}
			else if (Left == null && Right != null)
			{
				X = (int)Right - Width;
			}
			else
			{
				throw
				new
				Exception($"Неправильная пара параметров {{ Left, Right }}. Left = {Left}. Right = {Right}.");
			}




			if (Top != null && Bottom == null)
			{
				Y = (int)Top;
			}
			else if (Top == null && Bottom != null)
			{
				Y = (int)Bottom - Height;
			}
			else
			{
				throw
				new
				Exception($"Неправильная пара параметров {{ Top, Bottom }}. Top = {Top}. Bottom = {Bottom}.");
			}




			Location =
			new Point
			(
				x:		X,
				y:		Y
			);
		}
	}
}
