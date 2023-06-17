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

					if (TreeViewEventArgs.Node == null)
					{
						throw
						new
						ArgumentNullException($"TreeViewEventArgs.Node == null");
					}




					if (TreeViewEventArgs.Node is TreeNode_Папка)
					{
						var
						Выбранный_TreeNode_Папки =
						TreeViewEventArgs.Node as TreeNode_Папка;




						var
						Panel_Папка =
						new Panel_Папка(Выбранный_TreeNode_Папки.Id_Папки);




						Form_Главная.SplitContainer_Главный.Panel2.SuspendLayout();




						Form_Главная.SplitContainer_Главный.Panel2.Controls.Clear();

						Form_Главная.SplitContainer_Главный.Panel2.Controls.Add(Panel_Папка);




						Form_Главная.SplitContainer_Главный.Panel2.ResumeLayout();
					}
					else if (TreeViewEventArgs.Node is TreeNode_Запись)
					{
						var
						Выбранный_TreeNode_Записи =
						TreeViewEventArgs.Node as TreeNode_Запись;




						var
						Panel_Запись =
						new Panel_Запись(Выбранный_TreeNode_Записи.Id_Записи);




						Form_Главная.SplitContainer_Главный.Panel2.SuspendLayout();




						Form_Главная.SplitContainer_Главный.Panel2.Controls.Clear();

						Form_Главная.SplitContainer_Главный.Panel2.Controls.Add(Panel_Запись);




						Form_Главная.SplitContainer_Главный.Panel2.ResumeLayout();
					}
					else
					{
						throw
						new
						Exception($"TreeViewEventArgs.Node может быть объектом класса TreeNode_Папка или TreeNode_Запись, ничем иным. Тип объекта = {TreeViewEventArgs.Node.GetType().FullName}.");
					}
				}
			}
		}
	}
}
