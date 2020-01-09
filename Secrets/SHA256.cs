using System.Text;

namespace Secrets
{
	/* Методы этого класса вычисляют хэш SHA256
	 * Длина хэша - 32 байта
	*/
	public static class SHA256
	{
		public static byte[] Hash(byte[] Array)
		{
			using (var sha256 = System.Security.Cryptography.SHA256.Create())
			{
				return sha256.ComputeHash(Array);
			}
		}

		public static byte[] Hash(string String)
		{
			byte[] Bytes = Encoding.Unicode.GetBytes(String);
			return Hash(Bytes);
		}
	}
}
