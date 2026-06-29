namespace Task3.DTO
{
		public class LogEntry
		{
			public DateOnly Date { get; set; }
			public string Time { get; set; }
			public LevelEnum Level { get; set; }
			public string? Method { get; set; }
			public string Message { get; set; }
		}
}
