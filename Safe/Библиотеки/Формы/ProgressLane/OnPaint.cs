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
		}
	}
}
