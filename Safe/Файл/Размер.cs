using System;
using System.IO;




namespace Safe
{
	public
	static
	partial
	class
	Файл
	{
		/// <summary>
		/// Возвращает размер Файла Сейфа в байтах
		/// </summary>
		public
		static
		Int64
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
				return
				Файловый_Поток.Length;
			}
		}
	}
}
