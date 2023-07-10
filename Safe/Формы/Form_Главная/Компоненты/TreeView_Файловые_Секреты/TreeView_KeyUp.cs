using System;
using System.Windows.Forms;




namespace Safe.Формы
{
	public
	partial
	class
	Form_Главная
	{
		public
		static
		partial
		class
		Компоненты
		{
			public
			partial
			class
			TreeView_Файловые_Секреты
			{
				private
				void
				TreeView_KeyUp(object sender, KeyEventArgs e)
				{
					if (SelectedNode == null)
					{
						return;
					}




					if ((SelectedNode is TreeNode_Файловый_Секрет) == false)
					{
						throw
						new
						Exception($"SelectedNode может быть объектом класса TreeNode_Файловый_Секрет, ничем иным. Тип = {SelectedNode.GetType().FullName}.");
					}




					var
					TreeNode_Файлового_Секрета =
					SelectedNode as TreeNode_Файловый_Секрет;




					Имя_Последнего_Явно_Выбранного_Файлового_Секрета =
					TreeNode_Файлового_Секрета.Text;
				}
			}
		}
	}
}
