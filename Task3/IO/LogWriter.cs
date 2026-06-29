namespace Task3.IO
{
	public class LogEntryWriter : IDisposable
	{
		private readonly StreamWriter _outputWriter;
		private readonly StreamWriter _problemsWriter;

		public LogEntryWriter(string outputFilePath, string problemsFilePath)
		{
			_outputWriter = new StreamWriter(outputFilePath, append: false);
			_problemsWriter = new StreamWriter(problemsFilePath, append: false);
		}

		public void WriteEntry(string formattedLine)
		{
			_outputWriter.WriteLine(formattedLine);
		}

		public void WriteProblem(string rawLine)
		{
			_problemsWriter.WriteLine(rawLine);
		}

		public void Dispose()
		{
			_outputWriter.Flush();
			_outputWriter.Dispose();
			_problemsWriter.Flush();
			_problemsWriter.Dispose();
		}
	}
}
