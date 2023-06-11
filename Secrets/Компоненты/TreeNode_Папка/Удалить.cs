using System.Windows.Forms;




namespace Секреты.Компоненты
{
	public
	partial
	class
	TreeNode_Папка
	{
		private
		void
		Удалить()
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
