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
			TreeView_Строковые_Секреты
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




					if ((TreeNodeMouseClickEventArgs.Node is TreeNode_Строковый_Секрет) == false)
					{
						throw
						new
						Exception($"TreeNodeMouseClickEventArgs.Node может быть объектом класса TreeNode_Строковый_Секрет, ничем иным. Тип узла = {TreeNodeMouseClickEventArgs.Node.GetType().FullName}.");
					}




					var
					TreeNode_Строкового_Секрета =
					TreeNodeMouseClickEventArgs.Node as TreeNode_Строковый_Секрет;




					Имя_Последнего_Явно_Выбранного_Строкового_Секрета =
					TreeNode_Строкового_Секрета.Text;
				}
			}
		}
	}
}
