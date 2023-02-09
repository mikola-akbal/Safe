using System.Windows.Forms;

namespace Секреты
{
	/// <summary>
	/// 
	/// </summary>
	/// 
	/// <remarks>
	/// В версии 3 ещё нет маркера версии в начале файла
	/// </remarks>
	public static partial class Версия_3_В_Версию_4
	{
		public static void Преобразовать(string Пароль)
		{
			var Ответ = MessageBox.Show($"Преобразовать Версию 3 в Версию 4?", "Внимание!", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

			if (Ответ != DialogResult.OK)
			{
				throw new System.Exception("Преобразование Версии 3 в Версию 4 прервано!");
			}




			var Данные_Версия_3 = Файл_Версия_3.Прочитать(Пароль);




			var Данные = new Данные();

			Данные.Последнее_Сохранение = Данные_Версия_3.Последнее_Сохранение;

			Данные.Группы = Данные_Версия_3.Группы;

			Файл.Сохранить(Данные, Пароль);

			MessageBox.Show($"Преобразовано в Версию 4", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);

			throw new System.Exception($"Преобразовано в Версию 4");
		}
	}
}
