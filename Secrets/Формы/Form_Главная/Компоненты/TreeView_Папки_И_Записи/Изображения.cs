using System.Drawing;
using System.Windows.Forms;




namespace Секреты.Формы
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
				/// Изображения
				/// </summary>
				private
				static
				ImageList
				Изображения
				{
					get
					{
						if (изображения == null)
						{
							изображения = Создать_Изображения();
						}




						return
						изображения;
					}
				}




				private
				static
				ImageList
				изображения = null;




				private
				static
				ImageList
				Создать_Изображения()
				{
					var
					ImageList =
					new ImageList();




					ImageList.ColorDepth = ColorDepth.Depth32Bit;

					ImageList.ImageSize =
					new Size
					(
						width: 16,
						height: 16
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
	}
}
