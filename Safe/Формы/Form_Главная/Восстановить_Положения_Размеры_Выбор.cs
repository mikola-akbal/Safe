using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Утилиты;




namespace Сейф.Формы
{
	public
	partial
	class
	Form_Главная
	{
		private
		void
		Восстановить_Положения_Размеры_Выбор()
		{
			Int32?
			Form_Главная_Left =
			Настройки.Прочитать_Int32
			(
				Относительный_Путь: "Form_Main\\Left"
			);




			Int32?
			Form_Главная_Top =
			Настройки.Прочитать_Int32
			(
				Относительный_Путь: "Form_Main\\Top"
			);




			Int32?
			Form_Главная_Width =
			Настройки.Прочитать_Int32
			(
				Относительный_Путь: "Form_Main\\Width"
			);




			Int32?
			Form_Главная_Height =
			Настройки.Прочитать_Int32
			(
				Относительный_Путь: "Form_Main\\Height"
			);




			float?
			SplitContainer_Главный_Splitter =
			Настройки.Прочитать_Int32
			(
				Относительный_Путь: "SplitContainer_Main\\Splitter"
			);




			var
			Экран =
			Screen.FromControl(this);




			SuspendLayout();




			if (Form_Главная_Width  != null &&
				Form_Главная_Height != null)
			{
				if (Form_Главная_Width  > 0 &&
					Form_Главная_Height > 0 &&
					Form_Главная_Width  <= Экран.WorkingArea.Width &&
					Form_Главная_Height <= Экран.WorkingArea.Height)
				{
					Size =
					new Size
					(
						width:		(Int32)Form_Главная_Width,
						height:		(Int32)Form_Главная_Height
					);
				}
			}




			ResumeLayout();
		}
	}
}
