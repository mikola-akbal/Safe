using System.Drawing;
using System.Windows.Forms;




namespace Секреты.Формы
{
	/// <summary>
	/// Компоненты
	/// </summary>
	public
	static
	partial
	class
	Компоненты
	{
		/// <summary>
		/// Изображения Папок и Записей
		/// </summary>
		public
		static
		ImageList
		Изображения_Папок_И_Записей
		{
			get
			{
				if (изображения_папок_и_записей == null)
				{
					изображения_папок_и_записей = Создать_Изображения_Папок_И_Записей();
				}




				return
				изображения_папок_и_записей;
			}
		}




		private
		static
		ImageList
		изображения_папок_и_записей = null;




		private
		static
		ImageList
		Создать_Изображения_Папок_И_Записей()
		{
			var
			ImageList =
			new ImageList();




			ImageList.ColorDepth = ColorDepth.Depth32Bit;

			ImageList.ImageSize =
			new Size
			(
				width:	16,
				height:	16
			);

			ImageList.TransparentColor = Color.Transparent;

			ImageList.Images.Add
			(
				key: "Папка",
				image: Properties.Resources.Папка_16
			);

			ImageList.Images.Add
			(
				key: "Запись",
				image: Properties.Resources.Запись_16
			);




			return
			ImageList;
		}
	}
}
