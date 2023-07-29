namespace Safe.Формы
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

			Icon = Properties.Resources.Иконка_Приложения;




			SuspendLayout();




			if (Лицензия.Действительна == true)
			{
				TabControl_Лицензия.Controls.Remove(TabPage_Приобретение);
			}
			else
			{
				TabControl_Лицензия.Controls.Remove(TabPage_Действительна);
			}




			ResumeLayout();




			Отобразить();
		}
	}
}
