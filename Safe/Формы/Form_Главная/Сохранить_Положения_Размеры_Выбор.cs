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




			if (SplitContainer_Главный.Width > 0)
			{
				Настройки.Сохранить_Double
				(
					Относительный_Путь:		"SplitContainer_Main\\Splitter",
					Значение:				(double)SplitContainer_Главный.SplitterDistance / (double)SplitContainer_Главный.Width
				);
			}
		}
	}
}
