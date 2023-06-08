using System;
using System.Windows.Forms;




namespace Секреты.Формы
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
			ImageIndex = Компоненты.Индекс_Изображения_Записи;

			SelectedImageIndex = Компоненты.Индекс_Изображения_Записи;
		}
	}
}
