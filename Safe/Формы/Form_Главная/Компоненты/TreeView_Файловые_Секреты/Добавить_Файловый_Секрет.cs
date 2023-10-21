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
			TreeView_Файловые_Секреты
			{
				private
				void
				Добавить_Файловый_Секрет()
				{
					Form_Напоминание.Напоминание(this);




					var
					Запись =
					Safe.Данные.Изменяемые.Найти_Запись(Id_Записи);




					if (Запись == null)
					{
						throw
						new
						Exception($"Запись == null - так быть не должно. Id_Записи = {Id_Записи}.");
					}




					var
					Файловый_Секрет =
					new
					Файловый_Секрет();




					Файловый_Секрет.Id =
					Safe.Данные.Изменяемые.Новый_Id();

					Файловый_Секрет.Имя = "Новый Файловый Секрет";




					Запись.Файловые_Секреты.Add(Файловый_Секрет);




					var
					TreeNode_Файлового_Секрета =
					new
					TreeNode_Файловый_Секрет(Файловый_Секрет.Id);




					SuspendLayout();




					Nodes.Add(TreeNode_Файлового_Секрета);

					SelectedNode = TreeNode_Файлового_Секрета;




					ResumeLayout();




					TabPage_Файловые_Секреты.Найти()?.Отобразить();
				}
			}
		}
	}
}
