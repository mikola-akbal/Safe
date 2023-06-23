using System.Windows.Forms;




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
			TreeNode_Папка
			{
				/// <summary>
				/// Возвращает Вложенные TreeNode
				/// </summary>
				/// 
				/// <remarks>
				/// То же, что TreeNode_Папка.Nodes
				/// </remarks>
				private
				TreeNodeCollection
				Вложенные_TreeNode
				{
					get
					{
						return
						Nodes;
					}
				}
			}
		}
	}
}
