namespace Safe
{
	public
	partial
	class
	Form_Пароль : Form
	{
		public
		Form_Пароль()
		{
			InitializeComponent();

			Icon = Properties.Resources.Иконка_Приложения;

			Button_OK.Focus();
		}




		private
		void
		Button_OK_Click(object sender, EventArgs e)
		{
			DialogResult =
			DialogResult.OK;
		}




		private
		void
		Button_Отмена_Click(object sender, EventArgs e)
		{
			DialogResult =
			DialogResult.Cancel;
		}
	}
}
