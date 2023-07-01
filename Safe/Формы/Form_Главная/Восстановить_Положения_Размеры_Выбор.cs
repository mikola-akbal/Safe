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
			Form_Главная_Width =
			Настройки.Прочитать_Int32
			(
				Относительный_Путь: "MainForm.Width"
			);




			Int32?
			Form_Главная_Height =
			Настройки.Прочитать_Int32
			(
				Относительный_Путь: "MainForm.Height"
			);




			double?
			SplitContainer_Главный_Splitter =
			Настройки.Прочитать_Double
			(
				Относительный_Путь: "MainSplitter"
			);




			Int32?
			TabControl_Главный_Выбранная_Закладка =
			Настройки.Прочитать_Int32
			(
				Относительный_Путь: "SelectedPage"
			);




			double?
			TabPage_Строковые_Секреты_SplitContainer_Splitter =
			Настройки.Прочитать_Double
			(
				Относительный_Путь: "String.Secrets.Splitter"
			);




			double?
			TabPage_Файловые_Секреты_SplitContainer_Splitter =
			Настройки.Прочитать_Double
			(
				Относительный_Путь: "File.Secrets.Splitter"
			);




			var
			Экран =
			Screen.FromControl(this);




			SuspendLayout();




			if (Form_Главная_Width  != null &&
				Form_Главная_Height != null)
			{
				if (Form_Главная_Width < 0)
				{
					Form_Главная_Width = 0;
				}

				if (Form_Главная_Height < 0)
				{
					Form_Главная_Height = 0;
				}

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




			if (SplitContainer_Главный_Splitter != null)
			{
				SplitContainer_Главный.SplitterDistance =
				(int)Math.Round((double)SplitContainer_Главный_Splitter * SplitContainer_Главный.Width);
			}




			CenterToScreen();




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
