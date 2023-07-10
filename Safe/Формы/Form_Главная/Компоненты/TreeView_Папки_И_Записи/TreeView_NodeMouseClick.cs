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
				TreeView_NodeMouseClick
				(
					object sender,
					TreeNodeMouseClickEventArgs TreeNodeMouseClickEventArgs
				)
				{
					if (TreeNodeMouseClickEventArgs?.Node == null)
					{
						throw
						new
						ArgumentNullException("TreeNodeMouseClickEventArgs?.Node == null");
					}




					if (TreeNodeMouseClickEventArgs.Node is TreeNode_Папка)
					{
						var
						TreeNode_Папки =
						TreeNodeMouseClickEventArgs.Node as TreeNode_Папка;




						Id_Последнего_Явно_Выбранного_TreeNode =
						TreeNode_Папки.Id_Папки;
					}
					else if (TreeNodeMouseClickEventArgs.Node is TreeNode_Запись)
					{
						var
						TreeNode_Записи =
						TreeNodeMouseClickEventArgs.Node as TreeNode_Запись;




						Id_Последнего_Явно_Выбранного_TreeNode =
						TreeNode_Записи.Id_Записи;
					}
					else
					{
						throw
						new
						Exception($"TreeNodeMouseClickEventArgs.Node может быть объектом класса TreeNode_Папка или TreeNode_Запись, ничем иным. Тип = {TreeNodeMouseClickEventArgs.Node.GetType().FullName}.");
					}
				}
			}
		}
	}
}
