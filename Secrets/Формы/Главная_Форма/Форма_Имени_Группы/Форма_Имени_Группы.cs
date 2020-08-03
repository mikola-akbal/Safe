using System;
using System.Windows.Forms;

namespace Секреты
{
	public partial class Форма_Имени_Группы : Form
	{
		public Форма_Имени_Группы()
		{
			InitializeComponent();

			Icon = Properties.Resources.Иконка_Приложения;
		}




		/// <summary>
		/// Отображает модальное диалоговое окно выбора имени группы - вызов главным потоком.
		/// 
		/// Возвращает выбранное имя (может быть пустая строка).
		/// Возвращает null в случае отмены выбора.
		/// </summary>
		public static string Выбрать_Имя(string Начальное_Имя = null)
		{
			var Форма_Имени_Группы = new Форма_Имени_Группы();

			Форма_Имени_Группы.Поле_Имени.Text = Начальное_Имя;

			var Результат_Диалога = Форма_Имени_Группы.ShowDialog();

			if (Результат_Диалога != DialogResult.OK)
			{
				return null;
			}

			var Имя = Форма_Имени_Группы.Поле_Имени.Text;

			return Имя;
		}




		private void Кнопка_OK_Click(object sender, EventArgs e)
		{
			DialogResult = DialogResult.OK;
		}

		private void Кнопка_Отмена_Click(object sender, EventArgs e)
		{
			DialogResult = DialogResult.Cancel;
		}

		private void Поле_Имени_KeyPress(object sender, KeyPressEventArgs e)
		{
			// Если нажата Enter
			if (e.KeyChar == (char)Keys.Enter)
			{
				Кнопка_OK.PerformClick();
			}
		}
	}
}
