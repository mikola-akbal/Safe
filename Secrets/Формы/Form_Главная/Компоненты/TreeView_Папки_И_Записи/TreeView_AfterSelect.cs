using System;
using System.Windows.Forms;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Главная
	{
		private
		partial
		class
		Компоненты
		{
			public
			partial
			class
			TreeView_Папки_И_Записи
			{
				/// <summary>
				/// Обработчик события "AfterSelect"
				/// </summary>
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
						ArgumentNullException($"TreeViewEventArgs == null");
					}




					var
					Выбранный_TreeNode =
					TreeViewEventArgs.Node;




					if (Выбранный_TreeNode == null)
					{
						throw
						new
						ArgumentNullException($"Выбранный_TreeNode == null");
					}




					Подсветка();




					if (Выбранный_TreeNode is TreeNode_Папка)
					{
						var
						Выбранный_TreeNode_Папки =
						Выбранный_TreeNode as TreeNode_Папка;




						var
						Panel_Папка =
						new Panel_Папка(Выбранный_TreeNode_Папки.Id_Папки);




						var
						Form_Главная =
						Секреты.Формы.Form_Главная.Найти();




						if (Form_Главная != null)
						{
							Form_Главная.SplitContainer_Главный.Panel2.SuspendLayout();




							Form_Главная.SplitContainer_Главный.Panel2.Controls.Clear();

							Form_Главная.SplitContainer_Главный.Panel2.Controls.Add(Panel_Папка);




							Form_Главная.SplitContainer_Главный.Panel2.ResumeLayout();
						}
					}
					else if (Выбранный_TreeNode is TreeNode_Запись)
					{
						var
						Выбранный_TreeNode_Записи =
						Выбранный_TreeNode as TreeNode_Запись;




						var
						Panel_Запись =
						new Panel_Запись(Выбранный_TreeNode_Записи.Id_Записи);




						var
						Form_Главная =
						Секреты.Формы.Form_Главная.Найти();




						if (Form_Главная != null)
						{
							Form_Главная.SplitContainer_Главный.Panel2.SuspendLayout();




							Form_Главная.SplitContainer_Главный.Panel2.Controls.Clear();

							Form_Главная.SplitContainer_Главный.Panel2.Controls.Add(Panel_Запись);




							Form_Главная.SplitContainer_Главный.Panel2.ResumeLayout();
						}
					}
					else
					{
						throw
						new
						Exception($"Выбранный_TreeNode может быть объектом класса TreeNode_Папка или TreeNode_Запись, ничем иным. Тип объекта = {Выбранный_TreeNode.GetType().FullName}.");
					}
				}
			}
		}
	}
}
