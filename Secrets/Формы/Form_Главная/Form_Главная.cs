using System;
using System.Windows.Forms;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Главная : Form
	{
		public
		Form_Главная()
		{
			единственный_экземпляр = this;

			InitializeComponent();

			Icon = Properties.Resources.Иконка_Приложения;
		}




		private
		void
		Form_Главная_Load(object sender, EventArgs e)
		{
			TreeView_Папки_И_Записи.Отобразить();
		}




		private
		void
		Form_Главная_FormClosed(object sender, FormClosedEventArgs e)
		{
			Application.Exit();
		}
	}
}
