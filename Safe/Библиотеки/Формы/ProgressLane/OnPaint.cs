namespace Формы
{
	public
	partial
	class
	ProgressLane
	{
		protected
		override
		void
		OnPaint(PaintEventArgs PaintEventArgs)
		{
			// Call the OnPaint method of the base class.
			// Требуется для вызова событий

			base.OnPaint(PaintEventArgs);




			using (var Ручка_Границы = new Pen(Цвет_Границы))
			{
				var
				Прямоугольник =
				new Rectangle
				(
					location:	new Point
								(
									x:	0,
									y:	0
								),

					size:		new Size
								(
									width:		Size.Width - 1,
									height:		Size.Height - 1
								)
				);




				PaintEventArgs.Graphics.DrawRectangle
				(
					pen:	Ручка_Границы,
					rect:	Прямоугольник
				);
			}




			int
			Диапазон =
			Максимум - Минимум;




			if (Диапазон <= 0)
			{
				throw
				new
				Exception($"Диапазон ({Диапазон}) <= 0");
			}




			double
			Доля =
			((double)Значение - (double)Минимум) / (double)Диапазон;




			// Доля должна быть корректной, но на всякий случай

			if (Доля < 0)
			{
				Доля = 0;
			}

			if (Доля > 1)
			{
				Доля = 1;
			}




			int
			Доступная_Ширина =
			Size.Width - 3;




			int
			Ширина_Полосы =
			(int)
			Math.Round(Доля * Доступная_Ширина);




			// На всякий случай

			if (Ширина_Полосы < 0)
			{
				Ширина_Полосы = 0;
			}

			if (Ширина_Полосы > Доступная_Ширина)
			{
				Ширина_Полосы = Доступная_Ширина;
			}




			using (var Кисть_Полосы = new SolidBrush(Цвет_Полосы))
			{
				var
				Прямоугольник =
				new Rectangle
				(
					location:	new Point
								(
									x:	1,
									y:	1
								),

					size:		new Size
								(
									width:		Ширина_Полосы,
									height:		Size.Height - 3
								)
				);




				PaintEventArgs.Graphics.FillRectangle
				(
					brush:	Кисть_Полосы,
					rect:	Прямоугольник
				);
			}
		}
	}
}
