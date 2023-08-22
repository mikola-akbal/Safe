namespace
Утилиты
{
	public
	static
	partial
	class
	Настройки
	{
		/// <summary>
<<<<<<<< HEAD:Safe.Licensing/Библиотеки/Утилиты/Настройки/Типы/Int16/Прочитать_Int16.cs
		/// Синхронно читает настройку Int16, и возвращает её значение.
========
		/// Синхронно читает настройку Single, и возвращает её значение.
>>>>>>>> Continue:Safe/Библиотеки/Утилиты/Настройки/Типы/Single/Прочитать_Single.cs
		/// Если Настройка отсутствует, возвращает null.
		/// </summary>
		/// 
		/// <param name="Относительный_Путь">
		/// Относительный путь к файлу Настройки.
		/// Отсчитывается от папки Settings, находящейся рядом с исполнимым файлом.
		/// Например: "Folder\\SubFolder\\File".
		/// </param>
		public
		static
<<<<<<<< HEAD:Safe.Licensing/Библиотеки/Утилиты/Настройки/Типы/Int16/Прочитать_Int16.cs
		Int16?
		Прочитать_Int16(string Относительный_Путь)
========
		Single?
		Прочитать_Single(string Относительный_Путь)
>>>>>>>> Continue:Safe/Библиотеки/Утилиты/Настройки/Типы/Single/Прочитать_Single.cs
		{
			if (string.IsNullOrWhiteSpace(Относительный_Путь))
			{
				throw
				new
				Exception("Относительный_Путь равен null, или равен пустой строке, или равен строке, состоящей только из пробельных символов");
			}




			/// <summary>
			/// Полный путь к файлу Настройки
			/// </summary>
			string
			Полный_Путь =
			$"{Папка}\\{Относительный_Путь}";




			try
			{
				using
				(
					var
					Файловый_Поток =
					new FileStream
					(
						path:			Полный_Путь,
						mode:			FileMode.Open,
						access:			FileAccess.Read,
						share:			FileShare.Read,
						bufferSize:		4096
					)
				)
				{
<<<<<<<< HEAD:Safe.Licensing/Библиотеки/Утилиты/Настройки/Типы/Int16/Прочитать_Int16.cs
					if (Файловый_Поток.Length != sizeof(Int16))
					{
						throw
						new
						Exception($"Файловый_Поток.Length ({Файловый_Поток.Length}) != sizeof(Int16)");
========
					if (Файловый_Поток.Length != sizeof(Single))
					{
						throw
						new
						Exception($"Файловый_Поток.Length ({Файловый_Поток.Length}) != sizeof(Single) ({sizeof(Single)})");
>>>>>>>> Continue:Safe/Библиотеки/Утилиты/Настройки/Типы/Single/Прочитать_Single.cs
					}




					byte[]
					Байты_Значения =
					new
<<<<<<<< HEAD:Safe.Licensing/Библиотеки/Утилиты/Настройки/Типы/Int16/Прочитать_Int16.cs
					byte[sizeof(Int16)];
========
					byte[sizeof(Single)];
>>>>>>>> Continue:Safe/Библиотеки/Утилиты/Настройки/Типы/Single/Прочитать_Single.cs




					Файловый_Поток.Прочитать(Байты_Значения);




					return
					BitConverter.ToInt16
					(
						value:			Байты_Значения,
						startIndex:		0
					);
				}
			}
			catch (DirectoryNotFoundException)
			{
				return
				null;
			}
			catch (FileNotFoundException)
			{
				return
				null;
			}
		}




		/// <summary>
<<<<<<<< HEAD:Safe.Licensing/Библиотеки/Утилиты/Настройки/Типы/Int16/Прочитать_Int16.cs
		/// Асинхронно читает настройку Int16, и возвращает её значение.
========
		/// Асинхронно читает настройку Single, и возвращает её значение.
>>>>>>>> Continue:Safe/Библиотеки/Утилиты/Настройки/Типы/Single/Прочитать_Single.cs
		/// Если Настройка отсутствует, возвращает null.
		/// </summary>
		/// 
		/// <param name="Относительный_Путь">
		/// Относительный путь к файлу Настройки.
		/// Отсчитывается от папки Settings, находящейся рядом с исполнимым файлом.
		/// Например: "Folder\\SubFolder\\File".
		/// </param>
		public
		static
		async
<<<<<<<< HEAD:Safe.Licensing/Библиотеки/Утилиты/Настройки/Типы/Int16/Прочитать_Int16.cs
		Task<Int16?>
		Прочитать_Int16_Async(string Относительный_Путь)
========
		Task<Single?>
		Прочитать_Single_Async(string Относительный_Путь)
>>>>>>>> Continue:Safe/Библиотеки/Утилиты/Настройки/Типы/Single/Прочитать_Single.cs
		{
			if (string.IsNullOrWhiteSpace(Относительный_Путь))
			{
				throw
				new
				Exception("Относительный_Путь равен null, или равен пустой строке, или равен строке, состоящей только из пробельных символов");
			}




			/// <summary>
			/// Полный путь к файлу Настройки
			/// </summary>
			string
			Полный_Путь =
			$"{Папка}\\{Относительный_Путь}";




			try
			{
				using
				(
					var
					Файловый_Поток =
					new FileStream
					(
						path:			Полный_Путь,
						mode:			FileMode.Open,
						access:			FileAccess.Read,
						share:			FileShare.Read,
						bufferSize:		4096
					)
				)
				{
<<<<<<<< HEAD:Safe.Licensing/Библиотеки/Утилиты/Настройки/Типы/Int16/Прочитать_Int16.cs
					if (Файловый_Поток.Length != sizeof(Int16))
					{
						throw
						new
						Exception($"Файловый_Поток.Length ({Файловый_Поток.Length}) != sizeof(Int16)");
========
					if (Файловый_Поток.Length != sizeof(Single))
					{
						throw
						new
						Exception($"Файловый_Поток.Length ({Файловый_Поток.Length}) != sizeof(Single) ({sizeof(Single)})");
>>>>>>>> Continue:Safe/Библиотеки/Утилиты/Настройки/Типы/Single/Прочитать_Single.cs
					}




					byte[]
					Байты_Значения =
<<<<<<<< HEAD:Safe.Licensing/Библиотеки/Утилиты/Настройки/Типы/Int16/Прочитать_Int16.cs
					new byte[sizeof(Int16)];
========
					new byte[sizeof(Single)];
>>>>>>>> Continue:Safe/Библиотеки/Утилиты/Настройки/Типы/Single/Прочитать_Single.cs




					await
					Файловый_Поток.Прочитать_Async(Байты_Значения);




					return
					BitConverter.ToInt16
					(
						value:			Байты_Значения,
						startIndex:		0
					);
				}
			}
			catch (DirectoryNotFoundException)
			{
				return
				null;
			}
			catch (FileNotFoundException)
			{
				return
				null;
			}
		}
	}
}
