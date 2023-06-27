using System.Windows.Forms;




namespace Сейф.Формы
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
			TreeNode_Файловый_Секрет
			{
				private
				void
				Удалить_Файловый_Секрет()
				{
					var
					Ответ =
					MessageBox.Show
					(
						text:		$"Удалить Файловый Секрет \"{Text}\"?",
						caption:	"Подтверждение",
						buttons:	MessageBoxButtons.OKCancel,
						icon:		MessageBoxIcon.Question
					);




					if (Ответ != DialogResult.OK)
					{
						return;
					}




					Сейф.Данные.Изменяемые.Удалить_Файловый_Секрет(Id_Файлового_Секрета);

					Remove();
				}
			}
		}
	}
}
