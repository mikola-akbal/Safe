using System;




namespace Секреты.Формы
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
				Подсветка()
				{
					SuspendLayout();




					foreach (var TreeNode in Nodes)
					{
						if (TreeNode is TreeNode_Файловый_Секрет)
						{
							var
							TreeNode_Файлового_Секрета =
							TreeNode as TreeNode_Файловый_Секрет;




							TreeNode_Файлового_Секрета.Подсветка();
						}
						else
						{
							throw
							new
							Exception($"TreeNode может быть объектом класса TreeNode_Файловый_Секрет, ничем иным. Тип объекта = {TreeNode.GetType().FullName}.");
						}
					}




					ResumeLayout();
				}
			}
		}
	}
}
