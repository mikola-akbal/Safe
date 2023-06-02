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
		Установить_Контекстное_Меню_Записи(Запись Запись)
		{
			if (Запись == null)
			{
				return;
			}




			var Узел_Записи = this.Узел_Записи(Запись);

			if (Узел_Записи == null)
			{
				return;
			}




			var Контекстное_Меню = new ContextMenuStrip();

			ToolStripItem Пункт_Меню;

			if (Изменена_Ли_Запись(Запись))
			{
				Пункт_Меню = Контекстное_Меню.Items.Add($"Отменить изменения в записи \"{Запись.Имя}\"");

				Пункт_Меню.Click += delegate (object sender, EventArgs e) { Отменить_Изменения_В_Записи(Запись); };

				Контекстное_Меню.Items.Add("-");
			}

			Пункт_Меню = Контекстное_Меню.Items.Add($"Переместить запись \"{Запись.Имя}\" в другую папку");

			Пункт_Меню.Click += delegate (object sender, EventArgs e) { Переместить_Запись(Запись); };

			Контекстное_Меню.Items.Add("-");

			Пункт_Меню = Контекстное_Меню.Items.Add($"Удалить запись \"{Запись.Имя}\"");

			Пункт_Меню.Click += delegate (object sender, EventArgs e) { Удалить_Запись(Запись); };

			Узел_Записи.ContextMenuStrip = Контекстное_Меню;
		}
	}
}
