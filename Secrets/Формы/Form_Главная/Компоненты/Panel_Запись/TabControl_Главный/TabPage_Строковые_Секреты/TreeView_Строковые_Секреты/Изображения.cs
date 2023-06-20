using System;
using System.Drawing;
using System.Windows.Forms;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Главная
	{
		private
		partial
		class
		Компоненты
		{
			public
			partial
			class
			Panel_Запись
			{
				private
				partial
				class
				TabControl_Главный
				{
					private
					partial
					class
					TabPage_Строковые_Секреты
					{
						private
						partial
						class
						TreeView_Строковые_Секреты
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
									key: "Строковый_Секрет",
									image: Properties.Resources.Строковый_Секрет_16
								);




								return
								ImageList;
							}
						}
					}
				}
			}
		}
	}
}
