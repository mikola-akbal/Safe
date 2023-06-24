using System;
using System.IO;




namespace Секреты
{
	public
	static
	partial
	class
	Хранилище
	{
		/// <summary>
		/// Возвращает размер файла Хранилища в байтах
		/// </summary>
		public
		static
		Int32
		Размер()
		{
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
				if (Файловый_Поток.Length > Int32.MaxValue)
				{
					throw
					new
					Exception($"Файл Хранилища слишком большой ({Файловый_Поток.Length} байт)");
				}




				return
				(Int32)Файловый_Поток.Length;
			}
		}
	}
}
