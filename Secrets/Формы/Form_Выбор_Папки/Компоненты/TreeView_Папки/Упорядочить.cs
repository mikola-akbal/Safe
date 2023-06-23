using System;
using System.Collections;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Выбор_Папки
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
			TreeView_Папки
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
						if ((Первый is TreeNode_Папка) == false)
						{
							throw
							new
							Exception($"Первый object может быть объектом класса TreeNode_Папка, ничем иным. Тип узла = {Первый.GetType().FullName}.");
						}

						if ((Второй is TreeNode_Папка) == false)
						{
							throw
							new
							Exception($"Второй object может быть объектом класса TreeNode_Папка, ничем иным. Тип узла = {Второй.GetType().FullName}.");
						}




						var
						Первый_TreeNode_Папки =
						Первый as TreeNode_Папка;

						var
						Второй_TreeNode_Папки =
						Второй as TreeNode_Папка;




						return
						string.Compare
						(
							strA: Первый_TreeNode_Папки.Text,
							strB: Второй_TreeNode_Папки.Text,
							ignoreCase: true
						);
					}
				}
			}
		}
	}
}
