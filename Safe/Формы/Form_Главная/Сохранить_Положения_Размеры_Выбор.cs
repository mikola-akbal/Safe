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
			if (WindowState == FormWindowState.Normal)
			{
				Настройки.Сохранить_Int32
				(
					Относительный_Путь:		"Main.Width",
					Значение:				Width
				);




				Настройки.Сохранить_Int32
				(
					Относительный_Путь:		"Main.Height",
					Значение:				Height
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
