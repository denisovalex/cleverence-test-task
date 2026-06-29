using Task3.DTO;

namespace Task3.Formatters
{
	public class StandardLogEntryFormatter : ILogEntryFormatter
	{
		private const string DateFormat = "dd-MM-yyyy";
		private const string DefaultMethod = "DEFAULT";
		private const char Separator = '\t';

		private static readonly Dictionary<LevelEnum, string> LevelMap = new()
		{
			[LevelEnum.INFORMATION] = "INFO",
			[LevelEnum.INFO] = "INFO",
			[LevelEnum.WARNING] = "WARN",
			[LevelEnum.WARN] = "WARN",
			[LevelEnum.ERROR] = "ERROR",
			[LevelEnum.DEBUG] = "DEBUG"
		};

		public string Format(LogEntry entry)
		{
			var date = entry.Date.ToString(DateFormat);
			var time = entry.Time;
			if (!LevelMap.TryGetValue(entry.Level, out var level))
				throw new ArgumentOutOfRangeException(nameof(entry.Level), entry.Level, "Неизвестный уровень логгирования.");
			var method = string.IsNullOrEmpty(entry.Method) ? DefaultMethod : entry.Method;

			return string.Join(
				Separator,
				date,
				time,
				level,
				method,
				entry.Message);
		}
	}
}
