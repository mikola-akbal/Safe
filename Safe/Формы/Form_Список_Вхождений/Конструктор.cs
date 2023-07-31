namespace Safe.Формы
{
	public
	partial
	class
	Form_Список_Вхождений
	{
		public
		Form_Список_Вхождений
		(
			List<Вхождение> Список_Вхождений,
			Вид_Положения Вид_Положения,
			Point Положение
		)
		{
			InitializeComponent();




			SuspendLayout();




			Отобразить(Список_Вхождений);




			Установить_Положение
			(
				Вид_Положения:		Вид_Положения,
				Положение:			Положение
			);




			ResumeLayout();
		}
	}
}
