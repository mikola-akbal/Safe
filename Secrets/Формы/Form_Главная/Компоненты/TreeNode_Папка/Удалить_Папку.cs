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
			TreeNode_Папка
			{
				private
				void
				Удалить_Папку()
				{
					var
					Ответ =
					MessageBox.Show
					(
						text:		$"Удалить папку \"{Text}\"?",
						caption:	"Подтверждение",
						buttons:	MessageBoxButtons.OKCancel,
						icon:		MessageBoxIcon.Question
					);




					if (Ответ != DialogResult.OK)
					{
						return;
					}




					Секреты.Данные.Изменяемые.Удалить_Папку(Id_Папки);

					Remove();
				}
			}
		}
	}
}
