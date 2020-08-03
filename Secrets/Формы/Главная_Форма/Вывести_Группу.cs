using System;
using System.Drawing;
using System.Windows.Forms;

namespace Секреты
{
	public partial class Главная_Форма
	{
		private TreeNode Вывести_Группу(Группа Группа)
		{
			var Узел_Группы = Поле_Данных.Nodes.Add(Группа.Имя);

			Узел_Группы.Tag = Группа;

			Узел_Группы.ForeColor = Color.Navy;




			var Контекстное_Меню = new ContextMenuStrip();

			var Пункт_Меню = Контекстное_Меню.Items.Add($"Добавить запись в группу \"{Группа.Имя}\"");

			Пункт_Меню.Click += delegate (object sender, EventArgs e) { Добавить_Запись_В_Группу(Группа); };

			Пункт_Меню = Контекстное_Меню.Items.Add($"Изменить имя группы \"{Группа.Имя}\"");

			Пункт_Меню.Click += delegate (object sender, EventArgs e) { Изменить_Имя_Группы(Группа); };

			Контекстное_Меню.Items.Add("-");

			Пункт_Меню = Контекстное_Меню.Items.Add($"Удалить группу \"{Группа.Имя}\"");

			Пункт_Меню.Click += delegate (object sender, EventArgs e) { Удалить_Группу(Группа); };

			Узел_Группы.ContextMenuStrip = Контекстное_Меню;



			return Узел_Группы;
		}
	}
}
