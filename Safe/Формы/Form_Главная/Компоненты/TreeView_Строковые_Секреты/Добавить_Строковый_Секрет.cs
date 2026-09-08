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
			TreeView_Строковые_Секреты
			{
				private
				void
				Добавить_Строковый_Секрет()
				{
					var
					Запись =
					Workset.Данные.Изменяемые.Найти_Запись(Id_Записи);




					if (Запись == null)
					{
						throw
						new
						Exception($"Запись == null - так быть не должно. Id_Записи = {Id_Записи}.");
					}




					var
					Строковый_Секрет =
					new
					Строковый_Секрет();




					Строковый_Секрет.Id =
					Workset.Данные.Изменяемые.Новый_Id();

					Строковый_Секрет.Имя = Перевод.Получить("Новый Строковый Секрет");




					Запись.Строковые_Секреты.Add(Строковый_Секрет);




					var
					TreeNode_Строкового_Секрета =
					new
					TreeNode_Строковый_Секрет(Строковый_Секрет.Id);




					SuspendLayout();




					Nodes.Add(TreeNode_Строкового_Секрета);

					SelectedNode = TreeNode_Строкового_Секрета;




					ResumeLayout();




					TabPage_Строковые_Секреты.Найти()?.Отобразить();
				}
			}
		}
	}
}
