using System;
using System.Text;
using System.IO;
using Криптография;
using Утилиты;

namespace Секреты
{
	public static partial class Файл
	{
		/// <summary>
		/// Сохраняет Данные в Файл
		/// </summary>
		/// 
		/// <remarks>
		/// Устанавливает время последнего сохранения в сейчас
		/// </remarks>
		public static void Сохранить(Данные Данные, string Пароль)
		{
			byte[] Байты_Major = Неотрицательный_Int32.В_Массив_Байтов(Программа.Версия.Major);




			Данные.Последнее_Сохранение = DateTime.UtcNow;

			byte[] Байты_Данных = Данные.В_Массив_Байтов();




			byte[] Пакет;
			using (var Зашифрованный_Пакет = new Зашифрованный_Пакет(Криптография.Зашифрованный_Пакет.Хэш.SHA256, Пароль))
			{
				Пакет = Зашифрованный_Пакет.Зашифровать(Байты_Данных);
			}




			using (var Файловый_Поток = new FileStream(path: Путь,
													   mode: FileMode.Create,
													   access: FileAccess.Write,
													   share: FileShare.ReadWrite | FileShare.Delete,
													   bufferSize: 4096))
			{
				Файловый_Поток.Записать(Байты_Major);

				Файловый_Поток.Записать(Пакет);
			}
		}
	}
}
