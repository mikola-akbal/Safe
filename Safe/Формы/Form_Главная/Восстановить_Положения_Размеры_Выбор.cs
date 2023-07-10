using System;
using System.Windows.Forms;
using Утилиты;




namespace Safe.Формы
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
			Ширина =
			Настройки.Прочитать_Int32
			(
				Относительный_Путь: "Main.Width"
			);




			Int32?
			Высота =
			Настройки.Прочитать_Int32
			(
				Относительный_Путь: "Main.Height"
			);




			double?
			SplitContainer_Главный_Splitter =
			Настройки.Прочитать_Double
			(
				Относительный_Путь: "Main.Splitter"
			);




			Int32?
			TabControl_Секреты_Выбранная_Закладка =
			Настройки.Прочитать_Int32
			(
				Относительный_Путь: "SelectedPage"
			);




			double?
			TabPage_Строковые_Секреты_SplitContainer_Splitter =
			Настройки.Прочитать_Double
			(
				Относительный_Путь: "StringSecrets.Splitter"
			);




			double?
			TabPage_Файловые_Секреты_SplitContainer_Splitter =
			Настройки.Прочитать_Double
			(
				Относительный_Путь: "FileSecrets.Splitter"
			);




			var
			Экран =
			Screen.FromControl(this);




			SuspendLayout();




			if (Ширина  != null)
			{
				if (Ширина < 0)
				{
					Ширина = 0;
				}

				if (Ширина > Экран.WorkingArea.Width)
				{
					Ширина = Экран.WorkingArea.Width;
				}




				Width = (Int32)Ширина;
			}




			if (Высота != null)
			{
				if (Высота < 0)
				{
					Высота = 0;
				}

				if (Высота > Экран.WorkingArea.Height)
				{
					Высота = Экран.WorkingArea.Height;
				}




				Height = (Int32)Высота;
			}




			if (SplitContainer_Главный_Splitter != null)
			{
				SplitContainer_Главный.SplitterDistance =
				(int)
				Math.Round
				(
					(double)SplitContainer_Главный_Splitter *
					(double)SplitContainer_Главный.Width
				);
			}




			if (TabControl_Секреты_Выбранная_Закладка != null)
			{
				Компоненты.TabControl_Секреты.Выбранная_Закладка =
				(int)TabControl_Секреты_Выбранная_Закладка;
			}




			if (TabPage_Строковые_Секреты_SplitContainer_Splitter != null)
			{
				Компоненты.TabPage_Строковые_Секреты.Splitter =
				(double)TabPage_Строковые_Секреты_SplitContainer_Splitter;
			}




			if (TabPage_Файловые_Секреты_SplitContainer_Splitter != null)
			{
				Компоненты.TabPage_Файловые_Секреты.Splitter =
				(double)TabPage_Файловые_Секреты_SplitContainer_Splitter;
			}




			CenterToScreen();




			ResumeLayout();
		}
	}
}
