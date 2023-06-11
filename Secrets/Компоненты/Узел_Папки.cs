using System;
using System.Windows.Forms;




namespace Секреты.Компоненты
{
	/// <summary>
	/// Узел Папки
	/// </summary>
	public
	class
	Узел_Папки : TreeNode
	{
		/// <summary>
		/// Id Папки
		/// </summary>
		public
		Guid
		Id_Папки
		{ get; set; }




		public
		Узел_Папки()
		{
			ImageKey = "Папка";

			SelectedImageKey = "Папка";
		}
	}
}
