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
			TreeNode_Запись
			{
				private
				void
				Удалить_Запись()
				{
					var
					Ответ =
					MessageBox.Show
					(
						text:		$"Удалить запись \"{Text}\"?",
						caption:	"Подтверждение",
						buttons:	MessageBoxButtons.OKCancel,
						icon:		MessageBoxIcon.Question
					);




					if (Ответ != DialogResult.OK)
					{
						return;
					}




					Секреты.Данные.Изменяемые.Удалить_Запись(Id_Записи);

					Remove();
				}
			}
		}
	}
}
