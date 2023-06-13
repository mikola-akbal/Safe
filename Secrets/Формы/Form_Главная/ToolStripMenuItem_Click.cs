using System;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Главная
	{
		private
		void
		ToolStripMenuItem_Добавить_Корневую_Папку_Click(object sender, EventArgs e)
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
		ToolStripMenuItem_Добавить_Корневую_Папку_2_Click(object sender, EventArgs e)
		{
			TreeView_Папки_И_Записи.Добавить_Корневую_Папку();
		}




		private
		void
		ToolStripMenuItem_Добавить_Корневую_Запись_2_Click(object sender, EventArgs e)
		{
			TreeView_Папки_И_Записи.Добавить_Корневую_Запись();
		}




		private
		void
		ToolStripMenuItem_Сохранить_Click(object sender, EventArgs e)
		{
			Сохранить();
		}




		private
		void
		ToolStripMenuItem_Закрыть_Click(object sender, EventArgs e)
		{
			Close();
		}
	}
}
