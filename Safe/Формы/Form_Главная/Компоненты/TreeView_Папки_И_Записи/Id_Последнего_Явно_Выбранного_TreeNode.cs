using System;




namespace Сейф.Формы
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
				/// Id последнего явно выбранного TreeNode
				/// </summary>
				/// 
				/// <remarks>
				/// TreeNode может выбираться и вследствие исчезновения выбранного TreeNode
				/// в результате применения фильтра. В этом случае выбранным становится другой TreeNode.
				/// Но это нельзя считать явным выбором. Этот выбор - побочный.
				/// 
				/// Явный выбор - это мышью или клавиатурой.
				/// </remarks>
				private
				static
				Guid
				Id_Последнего_Явно_Выбранного_TreeNode =
				Guid.Empty;
			}
		}
	}
}
