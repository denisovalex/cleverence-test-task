using Task3.DTO;

namespace Task3.Parsers
{
	public class Format2Parser : ILogEntryParser
	{
		private const char FieldSeparator = '|';
		private const int ExpectedPartsCount = 5;
		private const string DateFormat = "yyyy-MM-dd";
		private static readonly Dictionary<string, LevelEnum> AllowedLevels = new()
		{
			["INFO"] = LevelEnum.INFO,
			["WARN"] = LevelEnum.WARN,
			["ERROR"] = LevelEnum.ERROR,
			["DEBUG"] = LevelEnum.DEBUG
		};

		public bool TryParse(string logEntry, out LogEntry result)
		{
			result = null;


			var parts = logEntry.Split(FieldSeparator, ExpectedPartsCount);
			if (parts.Length != ExpectedPartsCount) return false;

			var dateTimeParts = parts[0].Trim().Split(' ', 2);
			if (dateTimeParts.Length != 2) return false;

			if (!DateOnly.TryParseExact(dateTimeParts[0].Trim(), DateFormat, out var date))
				return false;

			var time = dateTimeParts[1].Trim();
			if (!TimeOnly.TryParse(time, out _))
				return false;

			if (!AllowedLevels.TryGetValue(parts[1].Trim(), out var level))
				return false;

			var method = parts[3].Trim();

			var message = parts[4].Trim();

			result = new LogEntry
			{
				Date = date,
				Time = time,
				Level = level,
				Method = string.IsNullOrEmpty(method) ? null : method,
				Message = message
			};

			return true;
		}
	}
}
