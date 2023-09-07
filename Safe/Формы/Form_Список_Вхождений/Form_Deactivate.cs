using Формы;




namespace
Safe.Формы
{
	public
	partial
	class
	Form_Список_Вхождений
	{
		private
		void
		Form_Список_Вхождений_Deactivate(object sender, EventArgs e)
		{
			Visible =
			false;




			Task.Run(Закрыть_Async);
		}




		private
		async
		Task
		Закрыть_Async()
		{
			await
			Task.Delay(2 * 1000);




			this.Вызвать_Close_Потоком_Которому_Принадлежит_Элемент_Управления();
		}
	}
}
