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
			TreeView_Строковые_Секреты
			{
				private
				void
				Подсветка()
				{
					SuspendLayout();




					foreach (var TreeNode in Nodes)
					{
						if (TreeNode is TreeNode_Строковый_Секрет)
						{
							var
							TreeNode_Строкового_Секрета =
							TreeNode as TreeNode_Строковый_Секрет;




							TreeNode_Строкового_Секрета.Подсветка();
						}
						else
						{
							throw
							new
							Exception($"TreeNode может быть объектом класса TreeNode_Строковый_Секрет, ничем иным. Тип объекта = {TreeNode.GetType().FullName}.");
						}
					}




					ResumeLayout();
				}
			}
		}
	}
}
