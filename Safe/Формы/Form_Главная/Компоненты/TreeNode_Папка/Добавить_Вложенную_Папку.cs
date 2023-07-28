using Safe.Сущности;




namespace Safe.Формы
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
				/// Добавляет новую Вложенную Папку
				/// </summary>
				private
				void
				Добавить_Вложенную_Папку()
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
					Вложенная_Папка =
					new Папка();




					Вложенная_Папка.Id =
					Safe.Данные.Изменяемые.Новый_Id();

					Вложенная_Папка.Имя = "Новая Вложенная Папка";




					Папка.Вложенные_Папки.Add(Вложенная_Папка);




					var
					TreeNode_Вложенной_Папки =
					new TreeNode_Папка(Вложенная_Папка.Id);




					TreeView_Папки_И_Записи.SuspendLayout();




					Nodes.Add(TreeNode_Вложенной_Папки);

					TreeView.SelectedNode = TreeNode_Вложенной_Папки;




					TreeView_Папки_И_Записи.ResumeLayout();
				}
			}
		}
	}
}
