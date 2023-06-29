using System;
using System.Drawing;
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




			double?
			SplitContainer_Главный_Splitter =
			Настройки.Прочитать_Double
			(
				Относительный_Путь: "SplitContainer_Main\\Splitter"
			);




			Int32?
			TabControl_Главный_Выбранная_Закладка =
			Настройки.Прочитать_Int32
			(
				Относительный_Путь: "TabControl_Main\\SelectedIndex"
			);




			double?
			TabPage_Строковые_Секреты_SplitContainer_Splitter =
			Настройки.Прочитать_Double
			(
				Относительный_Путь: "TabPage_String_Secrets\\Splitter"
			);




			double?
			TabPage_Файловые_Секреты_SplitContainer_Splitter =
			Настройки.Прочитать_Double
			(
				Относительный_Путь: "TabPage_File_Secrets\\Splitter"
			);




			var
			Экран =
			Screen.FromControl(this);




			SuspendLayout();




			if (Form_Главная_Width  != null &&
				Form_Главная_Height != null)
			{
				if (Form_Главная_Width  > 0 &&
					Form_Главная_Height > 0)
				{
					if (Form_Главная_Width > Экран.WorkingArea.Width)
					{
						Form_Главная_Width = Экран.WorkingArea.Width;
					}

					if (Form_Главная_Height > Экран.WorkingArea.Height)
					{
						Form_Главная_Height = Экран.WorkingArea.Height;
					}




					Size =
					new Size
					(
						width:		(Int32)Form_Главная_Width,
						height:		(Int32)Form_Главная_Height
					);
				}
			}




			if (Form_Главная_Left != null &&
				Form_Главная_Top  != null)
			{
				if (Form_Главная_Left < 0)
				{
					Form_Главная_Left = 0;
				}

				if (Form_Главная_Top < 0)
				{
					Form_Главная_Top = 0;
				}




				if (Form_Главная_Left + Width > Экран.WorkingArea.Right)
				{
					Form_Главная_Left =
					Экран.WorkingArea.Right - Width;




					if (Form_Главная_Left < 0)
					{
						Form_Главная_Left = 0;
					}
				}




				if (Form_Главная_Top + Height > Экран.WorkingArea.Bottom)
				{
					Form_Главная_Top =
					Экран.WorkingArea.Bottom - Height;




					if (Form_Главная_Top < 0)
					{
						Form_Главная_Top = 0;
					}
				}




				Location =
				new Point
				(
					x:	(Int32)Form_Главная_Left,
					y:	(Int32)Form_Главная_Top
				);
			}




			if (SplitContainer_Главный_Splitter != null)
			{
				if (SplitContainer_Главный_Splitter > 0 &&
					SplitContainer_Главный_Splitter < 1)
				{
					SplitContainer_Главный.SplitterDistance =
					(int)Math.Round((double)SplitContainer_Главный_Splitter * SplitContainer_Главный.Width);
				}
			}




			ResumeLayout();




			if (TabControl_Главный_Выбранная_Закладка != null)
			{
				Компоненты.TabControl_Главный.Выбранная_Закладка =
				(int)TabControl_Главный_Выбранная_Закладка;
			}




			if (TabPage_Строковые_Секреты_SplitContainer_Splitter != null)
			{
				Компоненты.TabPage_Строковые_Секреты.SplitContainer_Splitter =
				(double)TabPage_Строковые_Секреты_SplitContainer_Splitter;
			}




			if (TabPage_Файловые_Секреты_SplitContainer_Splitter != null)
			{
				Компоненты.TabPage_Файловые_Секреты.SplitContainer_Splitter =
				(double)TabPage_Файловые_Секреты_SplitContainer_Splitter;
			}
		}
	}
}
