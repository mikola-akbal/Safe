using System;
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
		Сохранить_Положения_Размеры_Выбор()
		{
			Int32?
			Ширина = null;

			Int32?
			Высота = null;




			if (WindowState == FormWindowState.Normal)
			{
				Ширина = Width;

				Высота = Height;
			}
			else if (WindowState == FormWindowState.Minimized ||
					 WindowState == FormWindowState.Maximized)
			{
				Ширина = RestoreBounds.Width;

				Высота = RestoreBounds.Height;
			}




			if (Ширина != null)
			{
				Настройки.Сохранить_Int32
				(
					Относительный_Путь:		"Main.Width",
					Значение:				(Int32)Ширина
				);
			}




			if (Высота != null)
			{
				Настройки.Сохранить_Int32
				(
					Относительный_Путь:		"Main.Height",
					Значение:				(Int32)Высота
				);
			}




			if (SplitContainer_Главный.Width > 0)
			{
				Настройки.Сохранить_Double
				(
					Относительный_Путь:		"Main.Splitter",
					Значение:				(double)SplitContainer_Главный.SplitterDistance / (double)SplitContainer_Главный.Width
				);
			}




			Настройки.Сохранить_Int32
			(
				Относительный_Путь:		"SelectedPage",
				Значение:				Компоненты.TabControl_Секреты.Выбранная_Закладка
			);




			Настройки.Сохранить_Double
			(
				Относительный_Путь:		"StringSecrets.Splitter",
				Значение:				Компоненты.TabPage_Строковые_Секреты.SplitContainer_Splitter
			);




			Настройки.Сохранить_Double
			(
				Относительный_Путь:		"FileSecrets.Splitter",
				Значение:				Компоненты.TabPage_Файловые_Секреты.SplitContainer_Splitter
			);
		}
	}
}
