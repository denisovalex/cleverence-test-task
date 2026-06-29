using Task3.DTO;

namespace Task3.Parsers
{
	public class LogEntryParserFactory
	{
		private readonly List<ILogEntryParser> _parsers;

		public LogEntryParserFactory(IEnumerable<ILogEntryParser> parsers)
		{
			_parsers = parsers.ToList();
		}

		public bool TryParse(string logEntry, out LogEntry result)
		{
			foreach (var parser in _parsers)
			{
				if (parser.TryParse(logEntry, out result))
					return true;
			}

			result = null;
			return false;
		}
	}
}
