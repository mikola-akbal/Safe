using System;
using System.Windows.Forms;




namespace Секреты
{
	public partial class Form_Изменение_Пароля : Form
	{
		private string Текущий_Пароль { get; set; }




		public Form_Изменение_Пароля(string Текущий_Пароль)
		{
			InitializeComponent();

			Icon = Properties.Resources.Иконка_Приложения;

			this.Текущий_Пароль = Текущий_Пароль;
		}




		private void Кнопка_Отмена_Click(object sender, EventArgs e)
		{
			DialogResult = DialogResult.Cancel;
		}




		public string Новый_Пароль { get; set; }

		private void Кнопка_Изменить_Click(object sender, EventArgs e)
		{
			if (Текущий_Пароль != Поле_Текущего_Пароля.Text)
			{
				MessageBox.Show("Неправильный текущий пароль", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

				return;
			}

			if (Поле_Подтверждения.Text != Поле_Нового_Пароля.Text)
			{
				MessageBox.Show("Новый пароль и подтверждение не совпадают", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

				return;
			}

			if (Поле_Нового_Пароля.Text == Текущий_Пароль)
			{
				MessageBox.Show("Новый пароль совпадает с текущим", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);

				return;
			}

			Новый_Пароль = Поле_Нового_Пароля.Text;

			DialogResult = DialogResult.OK;
		}
	}
}
