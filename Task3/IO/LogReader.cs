namespace Task3.IO
{
	public class LogEntryReader
	{
		public IEnumerable<string> ReadLines(string filePath)
		{
			using var reader = new StreamReader(filePath);
			string line;
			while ((line = reader.ReadLine()) != null)
			{
				yield return line;
			}
		}
	}
}
