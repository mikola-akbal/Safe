using System;
using System.Drawing;
using System.Windows.Forms;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Главная
	{
		private
		partial
		class
		Компоненты
		{
			public
			partial
			class
			Panel_Папка : Panel
			{
				/// <summary>
				/// Id Папки
				/// </summary>
				public
				Guid
				Id_Папки
				{ get; set; }




				/// <summary>
				/// Label "Имя папки"
				/// </summary>
				private
				Label
				Label_Имя;




				/// <summary>
				/// TextBox с именем Папки
				/// </summary>
				private
				TextBox
				TextBox_Имя;




				/// <summary>
				/// Label "Комментарий"
				/// </summary>
				private
				Label
				Label_Комментарий;




				/// <summary>
				/// TextBox с комментарием Папки
				/// </summary>
				private
				TextBox
				TextBox_Комментарий;
			}
		}
	}
}
