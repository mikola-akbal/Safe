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
				TreeView_AfterSelect
				(
					object sender,
					TreeViewEventArgs TreeViewEventArgs
				)
				{
					if (TreeViewEventArgs == null)
					{
						throw
						new
						ArgumentNullException("TreeViewEventArgs == null");
					}




					var
					Выбранный_TreeNode =
					TreeViewEventArgs.Node;




					if (Выбранный_TreeNode == null)
					{
						throw
						new
						ArgumentNullException("Выбранный_TreeNode == null");
					}




					Имя_Последнего_Выбранного_Строкового_Секрета =
					Выбранный_TreeNode.Text;




					Подсветка();




					if (Выбранный_TreeNode is TreeNode_Строковый_Секрет)
					{
						var
						Выбранный_TreeNode_Строкового_Секрета =
						Выбранный_TreeNode as TreeNode_Строковый_Секрет;




						var
						Panel_Строковый_Секрет =
						new Panel_Строковый_Секрет(Выбранный_TreeNode_Строкового_Секрета.Id_Строкового_Секрета);




						var
						TabPage_Строковые_Секреты =
						Компоненты.TabPage_Строковые_Секреты.Найти();




						if (TabPage_Строковые_Секреты != null)
						{
							TabPage_Строковые_Секреты.SplitContainer_Строковые_Секреты.Panel2.SuspendLayout();




							TabPage_Строковые_Секреты.SplitContainer_Строковые_Секреты.Panel2.Controls.Clear();

							TabPage_Строковые_Секреты.SplitContainer_Строковые_Секреты.Panel2.Controls.Add(Panel_Строковый_Секрет);




							TabPage_Строковые_Секреты.SplitContainer_Строковые_Секреты.Panel2.ResumeLayout();
						}
					}
					else
					{
						throw
						new
						Exception($"Выбранный_TreeNode может быть объектом класса TreeNode_Строковый_Секрет, ничем иным. Тип объекта = {Выбранный_TreeNode.GetType().FullName}.");
					}
				}




				/// <summary>
				/// Имя последнего выбранного Строкового Секрета
				/// </summary>
				private
				static
				string
				Имя_Последнего_Выбранного_Строкового_Секрета =
				String.Empty;
			}
		}
	}
}
