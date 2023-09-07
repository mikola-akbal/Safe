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
				private
				void
				Создать_Копию_Папки()
				{
					Form_Напоминание.Напоминание(this);




					var
					(Папка, Список) =
					Safe.Данные.Изменяемые.Найти_Папку_И_Список(Id_Папки);




					if (Папка == null)
					{
						throw
						new
						Exception("Папка == null - так быть не должно");
					}




					var
					Копия_Папки =
					Папка.Полная_Копия();




					Копия_Папки.Имя =
					"Копия " + Копия_Папки.Имя;




					Копия_Папки.Присвоить_Новые_Id_Дереву
					(
						Данные:									Safe.Данные.Изменяемые,
						Дополнительно_Проверяемая_Папка:		Копия_Папки
					);




					Список.Add(Копия_Папки);




					var
					TreeView_Папки_И_Записи =
					Компоненты.TreeView_Папки_И_Записи.Найти();




					if (TreeView_Папки_И_Записи != null)
					{
						TreeView_Папки_И_Записи.SuspendLayout();




						TreeView_Папки_И_Записи.Отобразить();




						var
						TreeNode_Папки =
						TreeView_Папки_И_Записи.Найти_TreeNode_Папки(Копия_Папки.Id);




						if (TreeNode_Папки != null)
						{
							TreeView_Папки_И_Записи.SelectedNode =
							TreeNode_Папки;
						}




						TreeView_Папки_И_Записи.ResumeLayout();
					}
				}
			}
		}
	}
}
