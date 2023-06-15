namespace Секреты.Формы
{
	public
	partial
	class
	Form_Выбор_Папки
	{
		private
		partial
		class
		Компоненты
		{
			/// <summary>
			/// TreeView Папок
			/// </summary>
			public
			partial
			class
			TreeView_Папки : Секреты.Компоненты.TreeView_Папки_И_Записи
			{
				public
				TreeView_Папки()
				{
					ImageList = Изображения;

					Создать_TreeNode_Корень();
				}
			}
		}
	}
}
