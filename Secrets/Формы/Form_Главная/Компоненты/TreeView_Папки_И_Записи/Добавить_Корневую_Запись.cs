using Секреты.Сущности;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Главная
	{
		private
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
				/// Добавляет Корневую Запись в TreeView_Папки_И_Записи
				/// </summary>
				public
				void
				Добавить_Корневую_Запись(Запись Корневая_Запись)
				{
					var
					TreeNode_Корневой_Записи =
					Добавить_TreeNode_Корневой_Записи(Корневая_Запись.Id);




					TreeNode_Корневой_Записи.Отобразить(Корневая_Запись);
				}
			}
		}
	}
}
