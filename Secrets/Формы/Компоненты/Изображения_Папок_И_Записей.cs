using System.ComponentModel;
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
		/// 
		/// <remarks>
		/// Для обновления изображений требуется добавить их в свойствах
		/// Form_Изображения_Папок_И_Записей.ImageList -
		/// тела изображений сохраняются в файле .resx в формате Base64
		/// </remarks>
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

			var resources =
			new ComponentResourceManager(typeof(Form_Изображения_Папок_И_Записей));

			ImageList.ImageStream =
			((ImageListStreamer)(resources.GetObject("ImageList_Изображения_Папок_И_Записей.ImageStream")));

			ImageList.Images.SetKeyName
			(
				index: Индекс_Изображения_Папки,
				name: "Папка_16.png"
			);

			ImageList.Images.SetKeyName
			(
				index: Индекс_Изображения_Записи,
				name: "Запись_16.png"
			);




			return
			ImageList;
		}




		/// <summary>
		/// Индекс изображения Папки
		/// </summary>
		public
		const
		int
		Индекс_Изображения_Папки = 0;




		/// <summary>
		/// Индекс изображения Записи
		/// </summary>
		public
		const
		int
		Индекс_Изображения_Записи = 1;
	}
}
