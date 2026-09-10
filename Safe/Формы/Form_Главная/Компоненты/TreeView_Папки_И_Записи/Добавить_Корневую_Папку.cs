using Safe.Сущности;




namespace
Safe.Формы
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
					Workset.Данные.Изменяемые.Новый_Id();

					Корневая_Папка.Имя = Перевод.Получить("Новая Корневая Папка");




					Workset.Данные.Изменяемые.Корневые_Папки.Add(Корневая_Папка);




					var
					TreeNode_Корневой_Папки =
					new
					TreeNode_Папка(Корневая_Папка.Id);




					SuspendLayout();




					Nodes.Add(TreeNode_Корневой_Папки);

					SelectedNode = TreeNode_Корневой_Папки;




					ResumeLayout();
				}
			}
		}
	}
}
