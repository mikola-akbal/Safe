using System;
using System.Windows.Forms;

namespace Секреты
{
	public partial class Форма_Json : Form
	{
		private Данные Исходные_Данные { get; set; }




		public Форма_Json(Данные Исходные_Данные)
		{
			InitializeComponent();

			Icon = Properties.Resources.Иконка_Приложения;

			this.Исходные_Данные = Исходные_Данные;

			Поле_Json.Text = Исходные_Данные.Получить_В_Виде_Json_Строки();
		}




		private void Форма_Json_Load(object sender, EventArgs e)
		{
			Поле_Json.Select(0, 0);
		}




		public Данные Изменённые_Данные { get; set; } = new Данные();

		private void Кнопка_OK_Click(object sender, EventArgs e)
		{
			string Json_Строка = Поле_Json.Text;

			bool Результат = Изменённые_Данные.Установить_Из_Json_Строки(Json_Строка);

			if (Результат)
			{
				DialogResult = DialogResult.OK;
			}
		}




		private void Кнопка_Отмена_Click(object sender, EventArgs e)
		{
			DialogResult = DialogResult.Cancel;
		}
	}
}
