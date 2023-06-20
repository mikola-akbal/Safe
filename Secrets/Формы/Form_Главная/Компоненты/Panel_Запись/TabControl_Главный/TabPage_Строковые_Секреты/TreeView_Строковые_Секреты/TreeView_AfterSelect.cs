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
			Panel_Запись
			{
				private
				partial
				class
				TabControl_Главный
				{
					private
					partial
					class
					TabPage_Строковые_Секреты
					{
						private
						partial
						class
						TreeView_Строковые_Секреты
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




								if (Выбранный_TreeNode is TreeNode_Строковый_Секрет)
								{
									var
									Выбранный_TreeNode_Строкового_Секрета =
									Выбранный_TreeNode as TreeNode_Строковый_Секрет;




									var
									Panel_Строковый_Секрет =
									new Panel_Строковый_Секрет(Выбранный_TreeNode_Строкового_Секрета.Id_Строкового_Секрета);




									//Form_Главная.Единственный_Экземпляр.SplitContainer_Главный.Panel2.SuspendLayout();




									//Form_Главная.Единственный_Экземпляр.SplitContainer_Главный.Panel2.Controls.Clear();

									//Form_Главная.Единственный_Экземпляр.SplitContainer_Главный.Panel2.Controls.Add(Panel_Строковый_Секрет);




									//Form_Главная.Единственный_Экземпляр.SplitContainer_Главный.Panel2.ResumeLayout();
								}
								else
								{
									throw
									new
									Exception($"Выбранный_TreeNode может быть объектом класса TreeNode_Строковый_Секрет, ничем иным. Тип объекта = {Выбранный_TreeNode.GetType().FullName}.");
								}
							}
						}
					}
				}
			}
		}
	}
}
