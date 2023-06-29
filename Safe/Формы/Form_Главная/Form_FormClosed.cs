using System.Windows.Forms;




namespace Сейф.Формы
{
	public
	partial
	class
	Form_Главная
	{
		private
		void
		Form_FormClosed(object sender, FormClosedEventArgs e)
		{
			Сохранить_Положения_Размеры_Выбор();

			Application.Exit();
		}
	}
}
