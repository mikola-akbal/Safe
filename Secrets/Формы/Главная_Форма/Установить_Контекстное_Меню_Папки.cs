using System;
using System.Windows.Forms;




namespace Секреты
{
	public
	partial
	class
	Главная_Форма
	{
		private
		void
		Установить_Контекстное_Меню_Папки(Папка Папка)
		{
			if (Папка == null)
			{
				return;
			}




			var Узел_Папки = this.Узел_Папки(Папка);

			if (Узел_Папки == null)
			{
				return;
			}




			var Контекстное_Меню = new ContextMenuStrip();

			ToolStripItem Пункт_Меню;

			if (Изменена_Ли_Папка(Папка))
			{
				Пункт_Меню = Контекстное_Меню.Items.Add($"Отменить изменения в папке \"{Папка.Имя}\"");

				Пункт_Меню.Click += delegate (object sender, EventArgs e) { Отменить_Изменения_В_Папке(Папка); };

				Контекстное_Меню.Items.Add("-");
			}

			Пункт_Меню = Контекстное_Меню.Items.Add($"Добавить запись в папку \"{Папка.Имя}\"");

			Пункт_Меню.Click += delegate (object sender, EventArgs e) { Добавить_Запись_В_Папку(Папка); };

			Пункт_Меню = Контекстное_Меню.Items.Add($"Изменить имя папки \"{Папка.Имя}\"");

			Пункт_Меню.Click += delegate (object sender, EventArgs e) { Изменить_Имя_Папки(Папка); };

			Контекстное_Меню.Items.Add("-");

			Пункт_Меню = Контекстное_Меню.Items.Add($"Удалить папку \"{Папка.Имя}\"");

			Пункт_Меню.Click += delegate (object sender, EventArgs e) { Удалить_Папку(Папка); };

			Узел_Папки.ContextMenuStrip = Контекстное_Меню;
		}
	}
}
