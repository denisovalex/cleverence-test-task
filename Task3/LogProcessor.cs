using Task3.Formatters;
using Task3.IO;
using Task3.Parsers;

namespace Task3
{
	public class LogProcessor
	{
		private readonly LogEntryReader _reader;
		private readonly LogEntryParserFactory _parserFactory;
		private readonly ILogEntryFormatter _formatter;

		public LogProcessor(
			LogEntryReader reader,
			LogEntryParserFactory parserFactory,
			ILogEntryFormatter formatter)
		{
			_reader = reader;
			_parserFactory = parserFactory;
			_formatter = formatter;
		}

		public void Process(string inputFilePath, string outputFilePath, string problemsFilePath)
		{
			using var writer = new LogEntryWriter(outputFilePath, problemsFilePath);

			foreach (var line in _reader.ReadLines(inputFilePath))
			{
				if (_parserFactory.TryParse(line, out var entry))
				{
					var formattedLine = _formatter.Format(entry);
					writer.WriteEntry(formattedLine);
				}
				else
				{
					writer.WriteProblem(line);
				}
			}
		}
	}
}
