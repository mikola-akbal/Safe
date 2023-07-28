namespace Safe.Формы
{
	public
	partial
	class
	Form_Главная
	{
		private
		void
		ToolStripMenuItem_Сохранить_Click(object sender, EventArgs e)
		{
			Form_Напоминание.Напоминание(this);




			Сохранить();
		}




		private
		void
		ToolStripMenuItem_Отменить_Изменения_Click(object sender, EventArgs e)
		{
			Form_Напоминание.Напоминание(this);




			Отменить_Изменения();
		}




		private
		void
		ToolStripMenuItem_Закрыть_Click(object sender, EventArgs e)
		{
			Form_Напоминание.Напоминание(this);




			Close();
		}




		private
		void
		ToolStripMenuItem_Добавить_Корневую_Папку_Click(object sender, EventArgs e)
		{
			Form_Напоминание.Напоминание(this);




			TreeView_Папки_И_Записи.Добавить_Корневую_Папку();
		}




		private
		void
		ToolStripMenuItem_Добавить_Корневую_Папку_2_Click(object sender, EventArgs e)
		{
			Form_Напоминание.Напоминание(this);




			TreeView_Папки_И_Записи.Добавить_Корневую_Папку();
		}




		private
		void
		ToolStripMenuItem_Добавить_Корневую_Запись_Click(object sender, EventArgs e)
		{
			Form_Напоминание.Напоминание(this);




			TreeView_Папки_И_Записи.Добавить_Корневую_Запись();
		}




		private
		void
		ToolStripMenuItem_Добавить_Корневую_Запись_2_Click(object sender, EventArgs e)
		{
			Form_Напоминание.Напоминание(this);




			TreeView_Папки_И_Записи.Добавить_Корневую_Запись();
		}




		private
		void
		ToolStripMenuItem_Свойства_Click(object sender, EventArgs e)
		{
			Form_Напоминание.Напоминание(this);




			var
			Form_Свойства =
			new Form_Свойства();




			Form_Свойства.ShowDialog();
		}




		private
		void
		ToolStripMenuItem_Изменить_Пароль_Click(object sender, EventArgs e)
		{
			Form_Напоминание.Напоминание(this);




			var
			Form_Изменение_Пароля =
			new Form_Изменение_Пароля();




			Form_Изменение_Пароля.ShowDialog();
		}




		private
		void
		ToolStripMenuItem_Лицензия_Click(object sender, EventArgs e)
		{
			// Здесь отображать Form "Напоминание" не надо




			var
			Form_Лицензия =
			new Safe.Формы.Form_Лицензия();




			Form_Лицензия.ShowDialog();
		}




		private
		void
		ToolStripMenuItem_О_Программе_Click(object sender, EventArgs e)
		{
			Form_Напоминание.Напоминание(this);




			var
			Form_О_Программе =
			new Safe.Формы.Form_О_Программе();




			Form_О_Программе.ShowDialog();
		}
	}
}
