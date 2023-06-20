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
			InitializeComponent();

			Icon = Properties.Resources.Иконка_Приложения;

			Единственный_Экземпляр = this;
		}




		private
		void
		Form_Load(object sender, EventArgs e)
		{
			TreeView_Папки_И_Записи.Отобразить();
		}
	}
}
