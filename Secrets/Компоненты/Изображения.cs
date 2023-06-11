using System.Drawing;
using System.Windows.Forms;




namespace Секреты.Компоненты
{
	/// <summary>
	/// Изображения
	/// </summary>
	public
	static
	class
	Изображения
	{
		/// <summary>
		/// Изображения Папок и Записей
		/// </summary>
		public
		static
		ImageList
		Папки_И_Записи
		{
			get
			{
				if (папки_и_записи == null)
				{
					папки_и_записи = Создать_Папки_И_Записи();
				}




				return
				папки_и_записи;
			}
		}




		private
		static
		ImageList
		папки_и_записи = null;




		private
		static
		ImageList
		Создать_Папки_И_Записи()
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
