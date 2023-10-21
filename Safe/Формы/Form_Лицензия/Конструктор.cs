namespace
Safe.Формы
{
	public
	partial
	class
	Form_Лицензия
	{
		public
		Form_Лицензия()
		{
			InitializeComponent();




			SuspendLayout();




			Icon = Properties.Resources.Иконка_Приложения;




			if (Лицензия.Действительна == true)
			{
				TabControl_Лицензия.Controls.Remove(TabPage_Приобретение);
			}
			else
			{
				TabControl_Лицензия.Controls.Remove(TabPage_Действительна);
			}




			Отобразить();

			Восстановить_Индекс_Выбранной_Закладки();




			ResumeLayout();
		}
	}
}
