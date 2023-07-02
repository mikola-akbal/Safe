using System;
using System.Windows.Forms;




namespace Сейф.Формы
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




					if ((TreeNodeMouseClickEventArgs.Node is TreeNode_Файловый_Секрет) == false)
					{
						throw
						new
						Exception($"TreeNodeMouseClickEventArgs.Node может быть объектом класса TreeNode_Файловый_Секрет, ничем иным. Тип = {TreeNodeMouseClickEventArgs.Node.GetType().FullName}.");
					}




					var
					TreeNode_Файлового_Секрета =
					TreeNodeMouseClickEventArgs.Node as TreeNode_Файловый_Секрет;




					Имя_Последнего_Явно_Выбранного_Файлового_Секрета =
					TreeNode_Файлового_Секрета.Text;
				}
			}
		}
	}
}
