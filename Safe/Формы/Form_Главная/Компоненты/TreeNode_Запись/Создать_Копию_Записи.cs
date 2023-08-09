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




					Копия_Записи.Id =
					Safe.Данные.Изменяемые.Новый_Id(Дополнительно_Проверяемая_Запись: Копия_Записи);





				}
			}
		}
	}
}
