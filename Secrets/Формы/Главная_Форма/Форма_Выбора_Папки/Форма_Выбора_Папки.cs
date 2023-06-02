using System;
using System.Drawing;
using System.Windows.Forms;

namespace Секреты
{
	public partial class Форма_Выбора_Папки : Form
	{
		public Форма_Выбора_Папки()
		{
			InitializeComponent();
		}




		/// <summary>
		/// Отображает модальное диалоговое окно выбора папки - вызов главным потоком.
		/// 
		/// Возвращает выбранную Папку.
		/// Возвращает null в случае отмены выбора.
		/// </summary>
		public
		static
		Папка
		Выбрать_Папку
		(
			Данные Данные,
			Папка Папка_Записи
		)
		{
			var Форма_Выбора_Папки = new Форма_Выбора_Папки();




			Форма_Выбора_Папки.Папки.SuspendLayout();

			foreach (var Папка in Данные.Папки)
			{
				if (Папка != Папка_Записи)
				{
					var Узел_Папки = Форма_Выбора_Папки.Папки.Nodes.Add(Папка.Имя);

					Узел_Папки.ForeColor = Color.Navy;

					Узел_Папки.Tag = Папка;
				}
			}

			Форма_Выбора_Папки.Папки.ResumeLayout();




			var Результат = Форма_Выбора_Папки.ShowDialog();

			if (Результат != DialogResult.OK)
			{
				return null;
			}

			return Форма_Выбора_Папки.Результат;
		}




		private Папка Результат { get; set; }

		private void Кнопка_OK_Click(object sender, EventArgs e)
		{
			var Выбранный_Узел = Папки.SelectedNode;

			if (Выбранный_Узел == null)
			{
				return;
			}

			Результат = Выбранный_Узел.Tag as Папка;

			DialogResult = DialogResult.OK;
		}

		private void Кнопка_Отмена_Click(object sender, EventArgs e)
		{
			DialogResult = DialogResult.Cancel;
		}

		private void Папки_KeyPress(object sender, KeyPressEventArgs e)
		{
			// Если нажата Enter
			if (e.KeyChar == (char)Keys.Enter)
			{
				Кнопка_OK.PerformClick();
			}
		}
	}
}
