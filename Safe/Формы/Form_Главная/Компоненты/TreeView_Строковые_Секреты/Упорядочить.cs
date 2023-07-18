using System.Collections;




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
			TreeView_Строковые_Секреты
			{
				private
				class
				Упорядочить : IComparer
				{
					public
					int
					Compare
					(
						object Первый,
						object Второй
					)
					{
						if ((Первый is TreeNode_Строковый_Секрет) == false)
						{
							throw
							new
							Exception($"Первый object может быть объектом класса TreeNode_Строковый_Секрет, ничем иным. Тип = {Первый.GetType().FullName}.");
						}

						if ((Второй is TreeNode_Строковый_Секрет) == false)
						{
							throw
							new
							Exception($"Второй object может быть объектом класса TreeNode_Строковый_Секрет, ничем иным. Тип = {Второй.GetType().FullName}.");
						}




						var
						Первый_TreeNode_Строкового_Секрета =
						Первый as TreeNode_Строковый_Секрет;

						var
						Второй_TreeNode_Строкового_Секрета =
						Второй as TreeNode_Строковый_Секрет;




						return
						string.Compare
						(
							strA:				Первый_TreeNode_Строкового_Секрета.Text,
							strB:				Второй_TreeNode_Строкового_Секрета.Text,
							comparisonType:		StringComparison.InvariantCultureIgnoreCase
						);
					}
				}
			}
		}
	}
}
