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
			TreeView_Папки
			{
				/// <summary>
				/// Возвращает Корневые TreeNode
				/// </summary>
				/// 
				/// <remarks>
				/// То же, что TreeView_Папки.TreeNode_Корень.Nodes
				/// </remarks>
				private
				TreeNodeCollection
				Корневые_TreeNode
				{
					get
					{
						return
						TreeNode_Корень.Nodes;
					}
				}
			}
		}
	}
}
