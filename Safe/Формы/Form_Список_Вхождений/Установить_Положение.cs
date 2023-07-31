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
			Угол Угол,
			Point Положение
		)
		{
			int X;

			int Y;




			switch (Угол)
			{
				case Угол.Левый_Верхний:
					{
						X = (int)Положение.X;

						Y = (int)Положение.Y;

						break;
					}

				case Угол.Левый_Нижний:
					{
						X = (int)Положение.X;

						Y = (int)Положение.Y - Height;

						break;
					}

				case Угол.Правый_Верхний:
					{
						X = (int)Положение.X - Width;

						Y = (int)Положение.Y;

						break;
					}

				case Угол.Правый_Нижний:
					{
						X = (int)Положение.X - Width;

						Y = (int)Положение.Y - Height;

						break;
					}

				default:
					{
						throw
						new
						ArgumentException($"Неизвестное значение параметра Угол: {Угол}");
					}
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
