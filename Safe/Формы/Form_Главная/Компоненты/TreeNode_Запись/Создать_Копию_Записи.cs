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
			TreeNode_Запись
			{
				private
				void
				Создать_Копию_Записи()
				{
					Form_Напоминание.Напоминание(this);




					var
					(Запись, Список) =
					Safe.Данные.Изменяемые.Найти_Запись_И_Список(Id_Записи);




					if (Запись == null)
					{
						throw
						new
						Exception("Запись == null - так быть не должно");
					}




					var
					Копия_Записи =
					Запись.Полная_Копия();




					Копия_Записи.Имя =
					"Копия " + Копия_Записи.Имя;




					Копия_Записи.Присвоить_Новые_Id_Дереву
					(
						Данные:									Safe.Данные.Изменяемые,
						Дополнительно_Проверяемая_Запись:		Копия_Записи
					);




					Список.Add(Копия_Записи);




					var
					TreeView_Папки_И_Записи =
					Компоненты.TreeView_Папки_И_Записи.Найти();




					if (TreeView_Папки_И_Записи != null)
					{
						TreeView_Папки_И_Записи.SuspendLayout();




						TreeView_Папки_И_Записи.Отобразить();




						var
						TreeNode_Записи =
						TreeView_Папки_И_Записи.Найти_TreeNode_Записи(Копия_Записи.Id);




						if (TreeNode_Записи != null)
						{
							TreeView_Папки_И_Записи.SelectedNode =
							TreeNode_Записи;
						}




						TreeView_Папки_И_Записи.ResumeLayout();
					}
				}
			}
		}
	}
}
