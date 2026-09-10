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
				/// Добавляет новую Корневую Запись
				/// </summary>
				public
				void
				Добавить_Корневую_Запись()
				{
					var
					Корневая_Запись =
					new
					Запись();




					Корневая_Запись.Id =
					Workset.Данные.Изменяемые.Новый_Id();

					Корневая_Запись.Имя = Перевод.Получить("Новая Корневая Запись");




					Workset.Данные.Изменяемые.Корневые_Записи.Add(Корневая_Запись);




					var
					TreeNode_Корневой_Записи =
					new
					TreeNode_Запись(Корневая_Запись.Id);




					SuspendLayout();




					Nodes.Add(TreeNode_Корневой_Записи);

					SelectedNode = TreeNode_Корневой_Записи;




					ResumeLayout();
				}
			}
		}
	}
}
