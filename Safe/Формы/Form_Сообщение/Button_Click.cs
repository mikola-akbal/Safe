using System;
using System.Windows.Forms;




namespace Сейф.Формы
{
	public
	partial
	class
	Form_Сообщение
	{
		private
		void
		Button_OK_Click(object sender, EventArgs e)
		{
			DialogResult =
			DialogResult.OK;
		}




		private
		void
		Button_Да_Click(object sender, EventArgs e)
		{
			DialogResult =
			DialogResult.Yes;
		}




		private
		void
		Button_Нет_Click(object sender, EventArgs e)
		{
			DialogResult =
			DialogResult.No;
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
