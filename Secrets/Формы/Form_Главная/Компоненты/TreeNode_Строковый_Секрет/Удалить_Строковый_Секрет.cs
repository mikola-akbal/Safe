using System.Windows.Forms;




namespace Секреты.Формы
{
	public
	partial
	class
	Form_Главная
	{
		public
		static
		partial
		class
		Компоненты
		{
			public
			partial
			class
			TreeNode_Строковый_Секрет
			{
				private
				void
				Удалить_Строковый_Секрет()
				{
					var
					Ответ =
					MessageBox.Show
					(
						text:		$"Удалить строковый секрет \"{Text}\"?",
						caption:	"Подтверждение",
						buttons:	MessageBoxButtons.OKCancel,
						icon:		MessageBoxIcon.Question
					);




					if (Ответ != DialogResult.OK)
					{
						return;
					}




					Секреты.Данные.Изменяемые.Удалить_Строковый_Секрет(Id_Строкового_Секрета);

					Remove();
				}
			}
		}
	}
}
