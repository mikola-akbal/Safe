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
			Настройки.Сохранить_Int32
			(
				Относительный_Путь:		"Form_Main\\WindowState",
				Значение:				(Int32)WindowState
			);




			if (WindowState == FormWindowState.Normal)
			{
				Настройки.Сохранить_Int32
				(
					Относительный_Путь:		"Form_Main\\Left",
					Значение:				Left
				);




				Настройки.Сохранить_Int32
				(
					Относительный_Путь:		"Form_Main\\Top",
					Значение:				Top
				);




				Настройки.Сохранить_Int32
				(
					Относительный_Путь:		"Form_Main\\Width",
					Значение:				Width
				);




				Настройки.Сохранить_Int32
				(
					Относительный_Путь:		"Form_Main\\Height",
					Значение:				Height
				);
			}




			if (SplitContainer_Главный.Width > 0)
			{
				Настройки.Сохранить_Double
				(
					Относительный_Путь:		"SplitContainer_Main\\Splitter",
					Значение:				(double)SplitContainer_Главный.SplitterDistance / (double)SplitContainer_Главный.Width
				);
			}




			Настройки.Сохранить_Int32
			(
				Относительный_Путь:		"TabControl_Main\\SelectedIndex",
				Значение:				Компоненты.TabControl_Главный.Выбранная_Закладка
			);




			Настройки.Сохранить_Double
			(
				Относительный_Путь:		"TabPage_String_Secrets\\Splitter",
				Значение:				Компоненты.TabPage_Строковые_Секреты.SplitContainer_Splitter
			);




			Настройки.Сохранить_Double
			(
				Относительный_Путь:		"TabPage_File_Secrets\\Splitter",
				Значение:				Компоненты.TabPage_Файловые_Секреты.SplitContainer_Splitter
			);
		}
	}
}
