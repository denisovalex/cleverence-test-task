using Task3.DTO;

namespace Task3.Parsers
{
	public interface ILogEntryParser
	{
		bool TryParse(string logEntry, out LogEntry result);
	}
}
