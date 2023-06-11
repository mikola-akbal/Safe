using System;
using System.Windows.Forms;




namespace Секреты.Компоненты
{
	/// <summary>
	/// Узел Записи
	/// </summary>
	public
	class
	Узел_Записи : TreeNode
	{
		/// <summary>
		/// Id Записи
		/// </summary>
		public
		Guid
		Id_Записи
		{ get; set; }




		public
		Узел_Записи()
		{
			ImageKey = "Запись";

			SelectedImageKey = "Запись";
		}
	}
}
