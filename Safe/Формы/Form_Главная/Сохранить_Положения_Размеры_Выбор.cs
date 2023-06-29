using System.Collections.Generic;
using System.Threading.Tasks;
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
			var
			Список =
			new List<Task>();




			Список.Add
			(
				Настройки.Сохранить_Int32_Async
				(
					Относительный_Путь:		"Form_Main\\Left",
					Значение:				Left
				)
			);




			Список.Add
			(
				Настройки.Сохранить_Int32_Async
				(
					Относительный_Путь:		"Form_Main\\Top",
					Значение:				Top
				)
			);




			Список.Add
			(
				Настройки.Сохранить_Int32_Async
				(
					Относительный_Путь:		"Form_Main\\Width",
					Значение:				Width
				)
			);




			Список.Add
			(
				Настройки.Сохранить_Int32_Async
				(
					Относительный_Путь:		"Form_Main\\Height",
					Значение:				Height
				)
			);




			if (SplitContainer_Главный.Width > 0)
			{
				Список.Add
				(
					Настройки.Сохранить_Float_Async
					(
						Относительный_Путь:		"SplitContainer_Main\\Splitter",
						Значение:				(float)SplitContainer_Главный.SplitterDistance / (float)SplitContainer_Главный.Width
					)
				);
			}




			Task.WaitAll(Список.ToArray());
		}
	}
}
