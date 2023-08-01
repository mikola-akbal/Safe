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
			Обработчик_Выбора Обработчик_Выбора,
			Угол Угол,
			Point Положение
		)
		{
			if (Список_Вхождений == null)
			{
				throw
				new
				ArgumentNullException("Список_Вхождений == null");
			}

			if (Обработчик_Выбора == null)
			{
				throw
				new
				ArgumentNullException("Обработчик_Выбора == null");
			}




			Обработчик_Выбора_ =
			Обработчик_Выбора;




			InitializeComponent();




			SuspendLayout();




			Отобразить(Список_Вхождений);

			Установить_Ширины_Колонок();




			Установить_Положение
			(
				Угол:			Угол,
				Положение:		Положение
			);




			ResumeLayout();
		}
	}
}
