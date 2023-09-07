using Утилиты;




namespace
Safe
{
	public
	static
	partial
	class
	Файл
	{
		/// <summary>
		/// Читает и возвращает версию Major Файла
		/// </summary>
		public
		static
		Int32
		Версия_Major()
		{
			byte[]
			Первые_20_Байт =
			new
			byte[16 + sizeof(Int32)];




			using
			(
				var
				Файловый_Поток =
				new FileStream
				(
					path:			Путь,
					mode:			FileMode.Open,
					access:			FileAccess.Read,
					share:			FileShare.Read,
					bufferSize:		4096
				)
			)
			{
				if (Файловый_Поток.Length < Первые_20_Байт.Length)
				{
					throw
					new
					Exception($"Файл слишком мал ({Представление_Размера(Файловый_Поток.Length)})");
				}




				Файловый_Поток.Прочитать(Первые_20_Байт);
			}




			Int32
			Смещение =
			0;




			System.Guid
			Идентификатор_Файла =
			Сериализация.Guid.Прочитать
			(
				Массив_Байтов:		Первые_20_Байт,
				Смещение:			ref Смещение
			);




			if (Идентификатор_Файла != Идентификатор)
			{
				throw
				new
				Exception("Файл не является файлом программы Safe");
			}




			Int32
			Версия_Major_Файла =
			Сериализация.Int32_Больший_Или_Равный_Нулю.Прочитать(Первые_20_Байт, ref Смещение);




			return
			Версия_Major_Файла;
		}
	}
}
