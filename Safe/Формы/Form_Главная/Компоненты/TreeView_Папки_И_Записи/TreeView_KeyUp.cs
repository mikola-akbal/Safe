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
			TreeView_Папки_И_Записи
			{
				private
				void
				TreeView_KeyUp(object sender, KeyEventArgs e)
				{
					if (SelectedNode == null)
					{
						return;
					}




					if (SelectedNode is TreeNode_Папка)
					{
						var
						TreeNode_Папки =
						SelectedNode as TreeNode_Папка;




						Id_Последнего_Явно_Выбранного_TreeNode =
						TreeNode_Папки.Id_Папки;
					}
					else if (SelectedNode is TreeNode_Запись)
					{
						var
						TreeNode_Записи =
						SelectedNode as TreeNode_Запись;




						Id_Последнего_Явно_Выбранного_TreeNode =
						TreeNode_Записи.Id_Записи;
					}
					else
					{
						throw
						new
						Exception($"SelectedNode может быть объектом класса TreeNode_Папка или TreeNode_Запись, ничем иным. Тип = {SelectedNode.GetType().FullName}.");
					}
				}
			}
		}
	}
}
