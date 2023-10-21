using System.Collections;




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
			TreeView_Папки_И_Записи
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
						if (((Первый is TreeNode_Папка) || (Первый is TreeNode_Запись)) == false)
						{
							throw
							new
							Exception($"Первый object может быть объектом класса TreeNode_Папка или TreeNode_Запись, ничем иным. Тип = {Первый.GetType().FullName}.");
						}

						if (((Второй is TreeNode_Папка) || (Второй is TreeNode_Запись)) == false)
						{
							throw
							new
							Exception($"Второй object может быть объектом класса TreeNode_Папка или TreeNode_Запись, ничем иным. Тип = {Второй.GetType().FullName}.");
						}




						const int Первый_Раньше = (-1);

						const int Первый_Позже = 1;




						// 4 комбинации

						if ((Первый is TreeNode_Папка) && (Второй is TreeNode_Запись))
						{
							return
							Первый_Раньше;
						}
						else if ((Первый is TreeNode_Запись) && (Второй is TreeNode_Папка))
						{
							return
							Первый_Позже;
						}
						else if ((Первый is TreeNode_Папка) && (Второй is TreeNode_Папка))
						{
							var
							Первый_TreeNode_Папки =
							Первый as TreeNode_Папка;

							var
							Второй_TreeNode_Папки =
							Второй as TreeNode_Папка;




							return
							string.Compare
							(
								strA:				Первый_TreeNode_Папки.Text,
								strB:				Второй_TreeNode_Папки.Text,
								comparisonType:		StringComparison.InvariantCultureIgnoreCase
							);
						}
						else if ((Первый is TreeNode_Запись) && (Второй is TreeNode_Запись))
						{
							var
							Первый_TreeNode_Записи =
							Первый as TreeNode_Запись;

							var
							Второй_TreeNode_Записи =
							Второй as TreeNode_Запись;




							return
							string.Compare
							(
								strA:				Первый_TreeNode_Записи.Text,
								strB:				Второй_TreeNode_Записи.Text,
								comparisonType:		StringComparison.InvariantCultureIgnoreCase
							);
						}
						else
						{
							throw
							new
							Exception($"Сюда исполнение доходить не должно");
						}
					}
				}
			}
		}
	}
}
