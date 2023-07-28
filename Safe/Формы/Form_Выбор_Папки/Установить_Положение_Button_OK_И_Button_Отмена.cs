namespace Safe.Формы
{
	public
	partial
	class
	Form_Выбор_Папки
	{
		private
		void
		Установить_Положение_Button_OK_И_Button_Отмена()
		{
			int
			Ширина_Свободного_Пространства =
			SplitContainer_Главный.Panel2.Width - Button_OK.Width - Button_Отмена.Width;




			int
			Интервал =
			Ширина_Свободного_Пространства / 3;




			SplitContainer_Главный.Panel2.SuspendLayout();




			Button_OK.Left = Интервал;

			Button_Отмена.Left = Button_OK.Right + Интервал;




			SplitContainer_Главный.Panel2.ResumeLayout();
		}
	}
}
