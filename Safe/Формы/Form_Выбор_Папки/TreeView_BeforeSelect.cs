namespace
Safe.Формы
{
	public
	partial
	class
	Form_Выбор_Папки
	{
		private
		void
		TreeView_Папки_BeforeSelect(object sender, TreeViewCancelEventArgs e)
		{
			Form_Напоминание.Напоминание(this);
		}
	}
}
