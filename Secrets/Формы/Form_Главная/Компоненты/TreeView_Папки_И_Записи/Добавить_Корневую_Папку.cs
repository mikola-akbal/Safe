using Секреты.Сущности;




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
			TreeView_Папки_И_Записи
			{
				/// <summary>
				/// Добавляет новую Корневую Папку
				/// </summary>
				public
				void
				Добавить_Корневую_Папку()
				{
					var
					Корневая_Папка =
					new Папка();




					Корневая_Папка.Id =
					Секреты.Данные.Изменяемые.Новый_Id();

					Корневая_Папка.Имя = "Новая корневая папка";




					Секреты.Данные.Изменяемые.Корневые_Папки.Add(Корневая_Папка);




					var
					TreeNode_Корневой_Папки =
					new TreeNode_Папка(Корневая_Папка.Id);




					TreeNode_Корневой_Папки.Отобразить(Корневая_Папка);




					SuspendLayout();




					Корневые_TreeNode.Add(TreeNode_Корневой_Папки);

					SelectedNode = TreeNode_Корневой_Папки;




					ResumeLayout();
				}
			}
		}
	}
}
