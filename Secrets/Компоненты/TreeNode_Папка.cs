using System;
using System.Windows.Forms;




namespace Секреты.Компоненты
{
	/// <summary>
	/// Узел Папки
	/// </summary>
	public
	class
	TreeNode_Папка : TreeNode
	{
		/// <summary>
		/// Id Папки
		/// </summary>
		public
		Guid
		Id_Папки
		{ get; set; }




		public
		TreeNode_Папка()
		{
			ImageKey = "Папка";

			SelectedImageKey = "Папка";
		}
	}
}
