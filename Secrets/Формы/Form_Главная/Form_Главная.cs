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

			TreeView_Папки_И_Записи.ImageList = Компоненты.Изображения_Папок_И_Записей;
		}




		private
		void
		Form_Главная_FormClosed(object sender, FormClosedEventArgs e)
		{
			Application.Exit();
		}




		private
		void
		Button_Очистить_Фильтр_Click(object sender, EventArgs e)
		{
			TextBox_Фильтр.Text = null;
		}




		private
		void
		TextBox_Фильтр_TextChanged(object sender, EventArgs e)
		{
			База_Данных.Отображаемая.Применить_Фильтр(TextBox_Фильтр.Text);

			Вывести_Отображаемые_Данные();
		}
	}
}
