using System.Windows.Forms;




namespace Секреты.Формы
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
				/// <summary>
				/// Возвращает Корневые TreeNode
				/// </summary>
				/// 
				/// <remarks>
				/// То же, что TreeView_Папки_И_Записи.Nodes
				/// </remarks>
				private
				TreeNodeCollection
				Корневые_TreeNode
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
