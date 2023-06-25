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
