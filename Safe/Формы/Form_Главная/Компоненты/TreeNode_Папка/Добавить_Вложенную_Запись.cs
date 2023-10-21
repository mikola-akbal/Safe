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
			TreeNode_Папка
			{
				/// <summary>
				/// Добавляет новую Вложенную Запись
				/// </summary>
				private
				void
				Добавить_Вложенную_Запись()
				{
					Form_Напоминание.Напоминание(this);




					var
					Папка =
					Safe.Данные.Изменяемые.Найти_Папку(Id_Папки);




					if (Папка == null)
					{
						throw
						new
						Exception($"Папка == null - так быть не должно. Id_Папки = {Id_Папки}.");
					}




					var
					Вложенная_Запись =
					new Запись();




					Вложенная_Запись.Id =
					Safe.Данные.Изменяемые.Новый_Id();

					Вложенная_Запись.Имя = "Новая Вложенная Запись";




					Папка.Вложенные_Записи.Add(Вложенная_Запись);




					var
					TreeNode_Вложенной_Записи =
					new TreeNode_Запись(Вложенная_Запись.Id);




					TreeView_Папки_И_Записи.SuspendLayout();




					Nodes.Add(TreeNode_Вложенной_Записи);

					TreeView.SelectedNode = TreeNode_Вложенной_Записи;




					TreeView_Папки_И_Записи.ResumeLayout();
				}
			}
		}
	}
}
