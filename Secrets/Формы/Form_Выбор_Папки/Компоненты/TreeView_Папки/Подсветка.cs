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
			public
			partial
			class
			TreeView_Папки
			{
				/// <summary>
				/// Подсветка TreeView_Папки.
				/// Проходит по всему дереву Папок.
				/// </summary>
				private
				void
				Подсветка()
				{
					SuspendLayout();




					TreeNode_Корень.Подсветка();




					ResumeLayout();
				}
			}
		}
	}
}
