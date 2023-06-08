using System;
using System.Windows.Forms;




namespace Секреты.Формы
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
			ImageIndex = Компоненты.Индекс_Изображения_Папки;

			SelectedImageIndex = Компоненты.Индекс_Изображения_Папки;
		}
	}
}
