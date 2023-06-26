using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;




namespace Сейф
{
	public
	static
	partial
	class
	Миграция_4_В_5
	{
		public partial class Form_Пароль : Form
		{
			public Form_Пароль()
			{
				InitializeComponent();
			}




			private
			void
			Button_Отмена_Click(object sender, EventArgs e)
			{
				DialogResult = DialogResult.Cancel;
			}




			private
			void
			Button_OK_Click(object sender, EventArgs e)
			{
				DialogResult = DialogResult.OK;
			}
		}
	}
}
