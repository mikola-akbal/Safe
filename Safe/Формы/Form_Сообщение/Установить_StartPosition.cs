namespace Safe.Формы
{
	public
	partial
	class
	Form_Сообщение
	{
		private
		void
		Установить_StartPosition(object Родительский_Объект)
		{
			StartPosition =
			Определить_StartPosition(Родительский_Объект);
		}




		private
		FormStartPosition
		Определить_StartPosition(object Родительский_Объект)
		{
			if (Родительский_Объект == null)
			{
				return
				FormStartPosition.CenterScreen;
			}




			Form
			Родительская_Форма;




			if (Родительский_Объект is Form)
			{
				Родительская_Форма =
				Родительский_Объект as Form;
			}
			else if (Родительский_Объект is Control)
			{
				var
				Родительский_Control =
				Родительский_Объект as Control;




				Родительская_Форма =
				Родительский_Control.FindForm();
			}
			else if (Родительский_Объект is TreeNode)
			{
				var
				Родительский_TreeNode =
				Родительский_Объект as TreeNode;




				Родительская_Форма =
				Родительский_TreeNode.TreeView?.FindForm();
			}
			else
			{
				return
				FormStartPosition.CenterScreen;
			}




			if (Родительская_Форма == null)
			{
				return
				FormStartPosition.CenterScreen;
			}




			if (Родительская_Форма.WindowState == FormWindowState.Normal ||
				Родительская_Форма.WindowState == FormWindowState.Maximized)
			{
				return
				FormStartPosition.CenterParent;
			}
			else if (Родительская_Форма.WindowState == FormWindowState.Minimized)
			{
				return
				FormStartPosition.CenterScreen;
			}
			else
			{
				return
				FormStartPosition.CenterScreen;
			}
		}
	}
}
