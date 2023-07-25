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
		OnPaintBackground(PaintEventArgs PaintEventArgs)
		{
			using (var Кисть_Фона = new SolidBrush(Цвет_Фона))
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




				PaintEventArgs.Graphics.FillRectangle
				(
					brush:	Кисть_Фона,
					rect:	Прямоугольник
				);
			}
		}
	}
}
