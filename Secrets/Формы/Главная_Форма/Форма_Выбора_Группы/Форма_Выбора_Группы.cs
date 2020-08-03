using System;
using System.Drawing;
using System.Windows.Forms;

namespace Секреты
{
	public partial class Форма_Выбора_Группы : Form
	{
		public Форма_Выбора_Группы()
		{
			InitializeComponent();
		}




		/// <summary>
		/// Отображает модальное диалоговое окно выбора группы - вызов главным потоком.
		/// 
		/// Возвращает выбранную Группу.
		/// Возвращает null в случае отмены выбора.
		/// </summary>
		public static Группа Выбрать_Группу(Данные Данные, Группа Группа_Записи)
		{
			var Форма_Выбора_Группы = new Форма_Выбора_Группы();




			Форма_Выбора_Группы.Группы.SuspendLayout();

			foreach (var Группа in Данные.Группы)
			{
				if (Группа != Группа_Записи)
				{
					var Узел_Группы = Форма_Выбора_Группы.Группы.Nodes.Add(Группа.Имя);

					Узел_Группы.ForeColor = Color.Navy;

					Узел_Группы.Tag = Группа;
				}
			}

			Форма_Выбора_Группы.Группы.ResumeLayout();




			var Результат = Форма_Выбора_Группы.ShowDialog();

			if (Результат != DialogResult.OK)
			{
				return null;
			}

			return Форма_Выбора_Группы.Результат;
		}




		private Группа Результат { get; set; }

		private void Кнопка_OK_Click(object sender, EventArgs e)
		{
			var Выбранный_Узел = Группы.SelectedNode;

			if (Выбранный_Узел == null)
			{
				return;
			}

			Результат = Выбранный_Узел.Tag as Группа;

			DialogResult = DialogResult.OK;
		}

		private void Кнопка_Отмена_Click(object sender, EventArgs e)
		{
			DialogResult = DialogResult.Cancel;
		}

		private void Группы_KeyPress(object sender, KeyPressEventArgs e)
		{
			// Если нажата Enter
			if (e.KeyChar == (char)Keys.Enter)
			{
				Кнопка_OK.PerformClick();
			}
		}
	}
}
