using Task3.DTO;

namespace Task3.Parsers
{
	public class Format1Parser : ILogEntryParser
	{
		private const char FieldSeparator = ' ';
		private const int ExpectedPartsCount = 4;
		private const string DateFormat = "dd.MM.yyyy";
		private static readonly Dictionary<string, LevelEnum> AllowedLevels = new()
		{
			["INFORMATION"] = LevelEnum.INFORMATION,
			["WARNING"] = LevelEnum.WARNING,
			["ERROR"] = LevelEnum.ERROR,
			["DEBUG"] = LevelEnum.DEBUG
		};

		public bool TryParse(string logEntry, out LogEntry result)
		{
			result = null;

			var parts = logEntry.Split(FieldSeparator, ExpectedPartsCount);
			if (parts.Length != ExpectedPartsCount) return false;

			if (!DateOnly.TryParseExact(parts[0].Trim(), DateFormat, out var date))
				return false;

			var time = parts[1].Trim();
			if (!TimeOnly.TryParse(time, out _))
				return false;

			if (!AllowedLevels.TryGetValue(parts[2].Trim(), out var level))
				return false;

			var message = parts[3].Trim();

			result = new LogEntry
			{
				Date = date,
				Time = time,
				Level = level,
				Method = null,
				Message = message
			};

			return true;
		}
	}
}
