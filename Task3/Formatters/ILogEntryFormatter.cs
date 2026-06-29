using Task3.DTO;

namespace Task3.Formatters
{
	public interface ILogEntryFormatter
	{
		string Format(LogEntry entry);
	}
}
