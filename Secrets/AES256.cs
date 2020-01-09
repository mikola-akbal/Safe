using System;
using System.Runtime.InteropServices;

namespace Secrets
{
	/* Шифрование с помощью AES256 - с длиной ключа 256 бит (32 байта).
	 * Используецца реализация acbaile режима сцепления блоков Random Delta - во внешней DLL x64.
	*/
	unsafe public static class AES256
	{
		private static class CryptographyDll
		{
			[DllImport("Cryptography.dll")]
			public static extern void AesKeyExpansion(void * Key, void * Expansion, void * InverseExpansion);

			[DllImport("Cryptography.dll")]
			public static extern void AesEncryptRandomDelta(void * Initial, void * Message, UInt64 Count, void * Expansion);

			[DllImport("Cryptography.dll")]
			public static extern void AesDecryptRandomDelta(void * Initial, void * Message, UInt64 Count, void * InverseExpansion);

			[DllImport("Cryptography.dll")]
			public static extern void * MemoryAllocate(UInt64 Length, UInt64 Levelling);

			[DllImport("Cryptography.dll")]
			public static extern void MemoryFree(void * Address, bool Erase);

			[DllImport("Cryptography.dll")]
			public static extern void MemoryCopy(void * Destination, void * Source, UInt64 Length);
		}

		/* Key - массив из 32 байтов ключа
		 * Expansion - массив из 240 байтов расширения для шифрования
		 * InverseExpansion - массив из 240 байтов расширения для дешифрования
		*/
		public static void KeyExpansion(byte[] Key, out byte[] Expansion, out byte[] InverseExpansion)
		{
			void * KeyBuffer = null;
			void * ExpansionBuffer = null;
			void * InverseExpansionBuffer = null;

			try
			{
				KeyBuffer = CryptographyDll.MemoryAllocate(32, 16);
				if (KeyBuffer == null)
				{
					throw new OutOfMemoryException("AES256.KeyExpansion - Не удалось выделить память");
				}

				var KeyMemory = Key.AsMemory();
				using (var KeyMemoryHandle = KeyMemory.Pin())
				{
					CryptographyDll.MemoryCopy(KeyBuffer, KeyMemoryHandle.Pointer, 32);
				}

				ExpansionBuffer = CryptographyDll.MemoryAllocate(240, 16);
				if (ExpansionBuffer == null)
				{
					throw new OutOfMemoryException("AES256.KeyExpansion - Не удалось выделить память");
				}

				InverseExpansionBuffer = CryptographyDll.MemoryAllocate(240, 16);
				if (InverseExpansionBuffer == null)
				{
					throw new OutOfMemoryException("AES256.KeyExpansion - Не удалось выделить память");
				}

				CryptographyDll.AesKeyExpansion(KeyBuffer, ExpansionBuffer, InverseExpansionBuffer);

				Expansion = new byte[240];

				var ExpansionMemory = Expansion.AsMemory();
				using (var ExpansionMemoryHandle = ExpansionMemory.Pin())
				{
					CryptographyDll.MemoryCopy(ExpansionMemoryHandle.Pointer, ExpansionBuffer, 240);
				}

				InverseExpansion = new byte[240];

				var InverseExpansionMemory = InverseExpansion.AsMemory();
				using (var InverseExpansionMemoryHandle = InverseExpansionMemory.Pin())
				{
					CryptographyDll.MemoryCopy(InverseExpansionMemoryHandle.Pointer, InverseExpansionBuffer, 240);
				}
			}
			finally
			{
				CryptographyDll.MemoryFree(KeyBuffer, true);
				CryptographyDll.MemoryFree(ExpansionBuffer, true);
				CryptographyDll.MemoryFree(InverseExpansionBuffer, true);
			}
		}

		/* Initial - вектор инициализации, который эта функция генерирует и шифрует, 16 байт
		 * Message - сообщение для шифрования, длина массива должна быть кратна 16 байтам
		 * Expansion - 240 байт расширения ключа, используемые для шифрования
		 * Encrypted - зашифрованное сообщение
		*/
		public static void EncryptRandomDelta(out byte[] Initial, byte[] Message, byte[] Expansion, out byte[] Encrypted)
		{
			if (Message.Length % 16 != 0)
			{
				throw new ArgumentOutOfRangeException("AES256.EncryptRandomDelta - Длина сообщения должна быть кратна 16 байтам");
			}

			void * InitialBuffer = null;
			void * OperationalBuffer = null;
			void * ExpansionBuffer = null;

			try
			{
				InitialBuffer = CryptographyDll.MemoryAllocate(16, 16);
				if (InitialBuffer == null)
				{
					throw new OutOfMemoryException("AES256.EncryptRandomDelta - Не удалось выделить память");
				}

				OperationalBuffer = CryptographyDll.MemoryAllocate((UInt64)Message.Length, 16);
				if (OperationalBuffer == null)
				{
					throw new OutOfMemoryException("AES256.EncryptRandomDelta - Не удалось выделить память");
				}

				ExpansionBuffer = CryptographyDll.MemoryAllocate(240, 16);
				if (ExpansionBuffer == null)
				{
					throw new OutOfMemoryException("AES256.EncryptRandomDelta - Не удалось выделить память");
				}

				var MessageMemory = Message.AsMemory();
				using (var MessageMemoryHandle = MessageMemory.Pin())
				{
					CryptographyDll.MemoryCopy(OperationalBuffer, MessageMemoryHandle.Pointer, (UInt64)Message.Length);
				}

				var ExpansionMemory = Expansion.AsMemory();
				using (var ExpansionMemoryHandle = ExpansionMemory.Pin())
				{
					CryptographyDll.MemoryCopy(ExpansionBuffer, ExpansionMemoryHandle.Pointer, 240);
				}

				CryptographyDll.AesEncryptRandomDelta(InitialBuffer, OperationalBuffer, (UInt64)Message.Length / 16, ExpansionBuffer);

				Initial = new byte[16];

				var InitialMemory = Initial.AsMemory();
				using (var InitialMemoryHandle = InitialMemory.Pin())
				{
					CryptographyDll.MemoryCopy(InitialMemoryHandle.Pointer, InitialBuffer, 16);
				}

				Encrypted = new byte[Message.Length];

				var EncryptedMemory = Encrypted.AsMemory();
				using (var EncryptedMemoryHandle = EncryptedMemory.Pin())
				{
					CryptographyDll.MemoryCopy(EncryptedMemoryHandle.Pointer, OperationalBuffer, (UInt64)Message.Length);
				}
			}
			finally
			{
				CryptographyDll.MemoryFree(InitialBuffer, true);
				CryptographyDll.MemoryFree(OperationalBuffer, true);
				CryptographyDll.MemoryFree(ExpansionBuffer, true);
			}
		}

		/* Initial - вектор инициализации, сгенерированный и зашифрованный функцией EncryptRandomDelta(), 16 байт
		 * 
		 * Message - сообщение для дешифрования, длина массива должна быть кратна 16 байтам,
		 * результат дешифрования сохраняецца сюда же
		 * 
		 * InverseExpansion - 240 байт расширения ключа, используемые для дешифрования
		*/
		public static void DecryptRandomDelta(byte[] Initial, byte[] Encrypted, byte[] InverseExpansion, out byte[] Decrypted)
		{
			if (Encrypted.Length % 16 != 0)
			{
				throw new ArgumentOutOfRangeException("AES256.DecryptRandomDelta - Длина сообщения должна быть кратна 16 байтам");
			}

			void * InitialBuffer = null;
			void * OperationalBuffer = null;
			void * InverseExpansionBuffer = null;

			try
			{
				InitialBuffer = CryptographyDll.MemoryAllocate(16, 16);
				if (InitialBuffer == null)
				{
					throw new OutOfMemoryException("AES256.DecryptRandomDelta - Не удалось выделить память");
				}

				OperationalBuffer = CryptographyDll.MemoryAllocate((UInt64)Encrypted.Length, 16);
				if (OperationalBuffer == null)
				{
					throw new OutOfMemoryException("AES256.DecryptRandomDelta - Не удалось выделить память");
				}

				InverseExpansionBuffer = CryptographyDll.MemoryAllocate(240, 16);
				if (InverseExpansionBuffer == null)
				{
					throw new OutOfMemoryException("AES256.DecryptRandomDelta - Не удалось выделить память");
				}

				var InitialMemory = Initial.AsMemory();
				using (var InitialMemoryHandle = InitialMemory.Pin())
				{
					CryptographyDll.MemoryCopy(InitialBuffer, InitialMemoryHandle.Pointer, 16);
				}

				var EncryptedMemory = Encrypted.AsMemory();
				using (var EncryptedMemoryHandle = EncryptedMemory.Pin())
				{
					CryptographyDll.MemoryCopy(OperationalBuffer, EncryptedMemoryHandle.Pointer, (UInt64)Encrypted.Length);
				}

				var InverseExpansionMemory = InverseExpansion.AsMemory();
				using (var InverseExpansionMemoryHandle = InverseExpansionMemory.Pin())
				{
					CryptographyDll.MemoryCopy(InverseExpansionBuffer, InverseExpansionMemoryHandle.Pointer, 240);
				}

				CryptographyDll.AesDecryptRandomDelta(InitialBuffer, OperationalBuffer, (UInt64)Encrypted.Length / 16, InverseExpansionBuffer);

				Decrypted = new byte[Encrypted.Length];

				var DecryptedMemory = Decrypted.AsMemory();
				using (var DecryptedMemoryHandle = DecryptedMemory.Pin())
				{
					CryptographyDll.MemoryCopy(DecryptedMemoryHandle.Pointer, OperationalBuffer, (UInt64)Encrypted.Length);
				}
			}
			finally
			{
				CryptographyDll.MemoryFree(InitialBuffer, true);
				CryptographyDll.MemoryFree(OperationalBuffer, true);
				CryptographyDll.MemoryFree(InverseExpansionBuffer, true);
			}
		}
	}
}
