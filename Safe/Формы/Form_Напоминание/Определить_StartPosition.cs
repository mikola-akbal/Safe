namespace Safe.Формы
{
	public
	partial
	class
	Form_Напоминание
	{
		private
		void
		Определить_StartPosition(object Родительский_Объект)
		{
			if (Родительский_Объект == null)
			{
				StartPosition =
				FormStartPosition.CenterScreen;




				return;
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




				if (Родительская_Форма == null)
				{
					StartPosition =
					FormStartPosition.CenterScreen;




					return;
				}
			}
			else if (Родительский_Объект is TreeNode)
			{
				var
				Родительский_TreeNode =
				Родительский_Объект as TreeNode;




				Родительская_Форма =
				Родительский_TreeNode.TreeView?.FindForm();




				if (Родительская_Форма == null)
				{
					StartPosition =
					FormStartPosition.CenterScreen;




					return;
				}
			}
			else
			{
				StartPosition =
				FormStartPosition.CenterScreen;




				return;
			}




			if (Родительская_Форма.WindowState == FormWindowState.Normal ||
				Родительская_Форма.WindowState == FormWindowState.Maximized)
			{
				StartPosition =
				FormStartPosition.CenterParent;




				return;
			}
			else if (Родительская_Форма.WindowState == FormWindowState.Minimized)
			{
				StartPosition =
				FormStartPosition.CenterScreen;




				return;
			}
			else
			{
				StartPosition =
				FormStartPosition.CenterScreen;




				return;
			}
		}
	}
}
