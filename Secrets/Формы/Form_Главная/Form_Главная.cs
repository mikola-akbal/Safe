using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;




namespace Секреты.Формы
{
	public partial class Form_Главная : Form
	{
		public Form_Главная()
		{
			InitializeComponent();

			Icon = Properties.Resources.Иконка_Приложения;
		}




		private void Form_Главная_FormClosed(object sender, FormClosedEventArgs e)
		{
			Application.Exit();
		}




		private void Button_Очистить_Фильтр_Click(object sender, EventArgs e)
		{
			TextBox_Фильтр.Text = null;
		}
	}
}
