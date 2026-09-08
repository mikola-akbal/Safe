namespace
Safe.Формы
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
			Сохранить();
		}




		private
		void
		ToolStripMenuItem_Отменить_Изменения_Click(object sender, EventArgs e)
		{
			Отменить_Изменения();
		}




		private
		void
		ToolStripMenuItem_Закрыть_Click(object sender, EventArgs e)
		{
			Close();
		}




		private
		void
		ToolStripMenuItem_Добавить_Корневую_Папку_Click(object sender, EventArgs e)
		{
			TreeView_Папки_И_Записи.Добавить_Корневую_Папку();
		}




		private
		void
		ToolStripMenuItem_Добавить_Корневую_Папку_2_Click(object sender, EventArgs e)
		{
			TreeView_Папки_И_Записи.Добавить_Корневую_Папку();
		}




		private
		void
		ToolStripMenuItem_Добавить_Корневую_Запись_Click(object sender, EventArgs e)
		{
			TreeView_Папки_И_Записи.Добавить_Корневую_Запись();
		}




		private
		void
		ToolStripMenuItem_Добавить_Корневую_Запись_2_Click(object sender, EventArgs e)
		{
			TreeView_Папки_И_Записи.Добавить_Корневую_Запись();
		}




		private
		void
		ToolStripMenuItem_Свойства_Click(object sender, EventArgs e)
		{
			var
			Form_Свойства =
			new
			Form_Свойства();




			Form_Свойства.ShowDialog();
		}




		private
		void
		ToolStripMenuItem_Изменить_Пароль_Click(object sender, EventArgs e)
		{
			var
			Form_Изменение_Пароля =
			new
			Form_Изменение_Пароля();




			Form_Изменение_Пароля.ShowDialog();
		}




		private
		void
		ToolStripMenuItem_Language_Click(object sender, EventArgs e)
		{
			var
			Form_Выбрать_Язык =
			new
			Safe.Формы.Form_Выбрать_Язык();




			Form_Выбрать_Язык.ShowDialog();
		}




		private
		void
		ToolStripMenuItem_О_Программе_Click(object sender, EventArgs e)
		{
			var
			Form_О_Программе =
			new
			Safe.Формы.Form_О_Программе();




			Form_О_Программе.ShowDialog();
		}
	}
}
