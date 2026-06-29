namespace Task2
{
	public class Program
	{
		static void Main()
		{
			StartReader(1);
			StartReader(2);
			StartReader(3);

			Thread.Sleep(500);

			StartWriter(1, 10);

			Thread.Sleep(500);

			StartReader(4);
			StartReader(5);

			Thread.Sleep(500);

			StartWriter(2, 10);


			Console.ReadLine();
		}

		static void StartReader(int id)
		{
			new Thread(() =>
			{
				Console.WriteLine($"{Now()} Reader {id} -> started");

				int value = CounterServer.GetCount();

				Console.WriteLine($"{Now()} Reader {id} <- finished (count = {value})");
			}).Start();
		}

		static void StartWriter(int id, int value)
		{
			new Thread(() =>
			{
				Console.WriteLine($"{Now()} Writer {id} -> started");

				CounterServer.AddToCount(value);

				Console.WriteLine($"{Now()} Writer {id} <- finished");
			}).Start();
		}

		static string Now() => DateTime.Now.ToString("HH:mm:ss.fff");
	}
}
