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
				/// Добавляет новую Корневую Запись
				/// </summary>
				public
				void
				Добавить_Корневую_Запись()
				{
					var
					Корневая_Запись =
					new Запись();




					Корневая_Запись.Id =
					Секреты.Данные.Изменяемые.Новый_Id();

					Корневая_Запись.Имя = "Новая корневая запись";




					Секреты.Данные.Изменяемые.Корневые_Записи.Add(Корневая_Запись);




					var
					TreeNode_Корневой_Записи =
					new TreeNode_Запись(Корневая_Запись.Id);




					TreeNode_Корневой_Записи.Отобразить(Корневая_Запись);




					SuspendLayout();




					Корневые_TreeNode.Add(TreeNode_Корневой_Записи);

					SelectedNode = TreeNode_Корневой_Записи;




					ResumeLayout();
				}
			}
		}
	}
}
