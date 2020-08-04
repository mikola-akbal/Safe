using System;
using System.Windows.Forms;

namespace Секреты
{
	public partial class Главная_Форма
	{
		private void Установить_Контекстное_Меню_Группы(Группа Группа)
		{
			if (Группа == null)
			{
				return;
			}




			var Узел_Группы = this.Узел_Группы(Группа);

			if (Узел_Группы == null)
			{
				return;
			}




			var Контекстное_Меню = new ContextMenuStrip();

			ToolStripItem Пункт_Меню;

			if (Изменена_Ли_Группа(Группа))
			{
				Пункт_Меню = Контекстное_Меню.Items.Add($"Отменить изменения в группе \"{Группа.Имя}\"");

				Пункт_Меню.Click += delegate (object sender, EventArgs e) { Отменить_Изменения_В_Группе(Группа); };

				Контекстное_Меню.Items.Add("-");
			}

			Пункт_Меню = Контекстное_Меню.Items.Add($"Добавить запись в группу \"{Группа.Имя}\"");

			Пункт_Меню.Click += delegate (object sender, EventArgs e) { Добавить_Запись_В_Группу(Группа); };

			Пункт_Меню = Контекстное_Меню.Items.Add($"Изменить имя группы \"{Группа.Имя}\"");

			Пункт_Меню.Click += delegate (object sender, EventArgs e) { Изменить_Имя_Группы(Группа); };

			Контекстное_Меню.Items.Add("-");

			Пункт_Меню = Контекстное_Меню.Items.Add($"Удалить группу \"{Группа.Имя}\"");

			Пункт_Меню.Click += delegate (object sender, EventArgs e) { Удалить_Группу(Группа); };

			Узел_Группы.ContextMenuStrip = Контекстное_Меню;
		}
	}
}
