using System;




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
				public
				partial
				class
				TreeNode_Запись
				{
					/// <summary>
					/// Возвращает TreeView_Папки_И_Записи, которому принадлежит этот TreeNode_Запись
					/// </summary>
					public
					TreeView_Папки_И_Записи
					TreeView_Папки_И_Записи
					{
						get
						{
							if (TreeView == null)
							{
								throw
								new
								Exception($"TreeView == null - так быть не должно");
							}

							if (!(TreeView is TreeView_Папки_И_Записи))
							{
								throw
								new
								Exception($"TreeView не является TreeView_Папки_И_Записи - так быть не должно");
							}




							var
							TreeView_Папки_И_Записи =
							TreeView as TreeView_Папки_И_Записи;




							return
							TreeView_Папки_И_Записи;
						}
					}
				}
			}
		}
	}
}
