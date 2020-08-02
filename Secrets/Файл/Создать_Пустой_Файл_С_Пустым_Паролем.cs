namespace Секреты
{
	public static partial class Файл
	{
		/// <summary>
		/// Создать пустой Файл с пустым паролем
		/// </summary>
		public static void Создать_Пустой_Файл_С_Пустым_Паролем()
		{
			Шифрование.Пароль = "";

			var Данные = new Данные();

			Сохранить(Данные);
		}
	}
}
