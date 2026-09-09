using static Safe.Формы.Form_Главная.Компоненты;

namespace
Safe.Формы
{
	public
	partial
	class
	Form_Главная
	{
		public
		void
		Перевести()
		{
			SuspendLayout();

			Text = Перевод.Получить("Safe");

			ToolStripMenuItem_Файл.Text = Перевод.Получить("Файл");
			ToolStripMenuItem_Сохранить.Text = Перевод.Получить("Сохранить");
			ToolStripMenuItem_Отменить_Изменения.Text = Перевод.Получить("Отменить изменения");
			ToolStripMenuItem_Закрыть.Text = Перевод.Получить("Закрыть");

			ToolStripMenuItem_Данные.Text = Перевод.Получить("Данные");
			ToolStripMenuItem_Добавить_Корневую_Папку.Text = Перевод.Получить("Добавить Корневую Папку");
			ToolStripMenuItem_Добавить_Корневую_Запись.Text = Перевод.Получить("Добавить Корневую Запись");
			ToolStripMenuItem_Свойства.Text = Перевод.Получить("Свойства");

			ToolStripMenuItem_Пароль.Text = Перевод.Получить("Пароль");
			ToolStripMenuItem_Изменить_Пароль.Text = Перевод.Получить("Изменить пароль");

			ToolStripMenuItem_Справка.Text = Перевод.Получить("Справка");
			ToolStripMenuItem_О_Программе.Text = Перевод.Получить("О программе");

			ToolStripMenuItem_Добавить_Корневую_Папку_2.Text = Перевод.Получить("Добавить Корневую Папку");
			ToolStripMenuItem_Добавить_Корневую_Запись_2.Text = Перевод.Получить("Добавить Корневую Запись");

			TreeView_Папки_И_Записи.Перевести();

			foreach(var Control in SplitContainer_Главный.Panel2.Controls)
			{
				if (Control is Panel_Папка)
				{
					var
					Panel_Папка =
					Control as Panel_Папка;

					Panel_Папка.Перевести();
				}
				else if (Control is Panel_Запись)
				{
					var
					Panel_Запись =
					Control as Panel_Запись;

					Panel_Запись.Перевести();
				}
			}

			ResumeLayout(false);
			PerformLayout();
		}
	}
}
