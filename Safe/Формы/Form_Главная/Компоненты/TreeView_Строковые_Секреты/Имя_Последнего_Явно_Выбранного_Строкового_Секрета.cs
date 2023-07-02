using System;
using System.Windows.Forms;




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
			TreeView_Строковые_Секреты
			{
				/// <summary>
				/// Имя последнего явно выбранного Строкового Секрета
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
				string
				Имя_Последнего_Явно_Выбранного_Строкового_Секрета =
				String.Empty;
			}
		}
	}
}
