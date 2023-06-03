using System.Reflection;
using System.Text;
using System.Windows.Forms;




namespace Секреты
{
	public partial class Form_О_Программе : Form
	{
		public Form_О_Программе()
		{
			InitializeComponent();

			Icon = Properties.Resources.Иконка_Приложения;

			Поле_О_Программе.Text = О_Программе;
		}




		private string О_Программе
		{
			get
			{
				var Строитель_Строки = new StringBuilder(1000);

				Строитель_Строки.Append("Секреты");
				Строитель_Строки.Append("\r\n");

				var Права_Копирования = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyCopyrightAttribute>();

				Строитель_Строки.Append(Права_Копирования.Copyright);
				Строитель_Строки.Append("\r\n");

				var Версия = Assembly.GetExecutingAssembly().GetName().Version;

				Строитель_Строки.Append($"Версия {Версия.Major}.{Версия.Revision}");
				Строитель_Строки.Append("\r\n\r\n");

				Строитель_Строки.Append("Хэш пароля SHA2-256");
				Строитель_Строки.Append("\r\n");
				Строитель_Строки.Append("Шифрование AES-256 Random Delta");
				Строитель_Строки.Append("\r\n\r\n");
				Строитель_Строки.Append("Программа предоставляется по принципу \"КАК ЕСТЬ\", без каких-либо явных или неявных гарантий.");

				return Строитель_Строки.ToString();
			}
		}
	}
}
