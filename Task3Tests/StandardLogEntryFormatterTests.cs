using Task3.DTO;
using Task3.Formatters;

namespace Task3Tests
{
	[TestClass]
	public class StandardLogEntryFormatterTests
	{
		private readonly StandardLogEntryFormatter _formatter = new();

		[TestMethod]
		public void Format_EntryWithMethod()
		{
			var entry = new LogEntry
			{
				Date = new DateOnly(2025, 3, 10),
				Time = "15:14:51.5882",
				Level = LevelEnum.INFO,
				Method = "MobileComputer.GetDeviceId",
				Message = "Код устройства: '@MINDEO-M40-D-410244015546'"
			};

			var formatted = _formatter.Format(entry);

			Assert.AreEqual(
				"10-03-2025\t15:14:51.5882\tINFO\tMobileComputer.GetDeviceId\tКод устройства: '@MINDEO-M40-D-410244015546'",
				formatted);
		}

		[TestMethod]
		public void Format_EntryWithoutMethod()
		{
			var entry = new LogEntry
			{
				Date = new DateOnly(2025, 3, 10),
				Time = "15:14:49.523",
				Level = LevelEnum.INFO,
				Method = null,
				Message = "Версия программы: '3.4.0.48729'"
			};

			var formatted = _formatter.Format(entry);

			Assert.AreEqual(
				"10-03-2025\t15:14:49.523\tINFO\tDEFAULT\tВерсия программы: '3.4.0.48729'",
				formatted);
		}

		[TestMethod]
		public void Format_EmptyMessage()
		{
			var entry = new LogEntry
			{
				Date = new DateOnly(2025, 3, 10),
				Time = "15:14:49.523",
				Level = LevelEnum.ERROR,
				Method = null,
				Message = string.Empty
			};

			var formatted = _formatter.Format(entry);

			Assert.AreEqual("10-03-2025\t15:14:49.523\tERROR\tDEFAULT\t", formatted);
		}

		[TestMethod]
		public void Format_AllLevels()
		{
			var entry = new LogEntry
			{
				Date = new DateOnly(2025, 3, 10),
				Time = "15:14:51.5882",
				Level = LevelEnum.INFORMATION,
				Method = "MobileComputer.GetDeviceId",
				Message = "Код устройства: '@MINDEO-M40-D-410244015546'"
			};

			var formatted = _formatter.Format(entry);

			Assert.AreEqual(
				"10-03-2025\t15:14:51.5882\tINFO\tMobileComputer.GetDeviceId\tКод устройства: '@MINDEO-M40-D-410244015546'",
				formatted);

			entry = new LogEntry
			{
				Date = new DateOnly(2025, 3, 10),
				Time = "15:14:51.5882",
				Level = LevelEnum.INFO,
				Method = "MobileComputer.GetDeviceId",
				Message = "Код устройства: '@MINDEO-M40-D-410244015546'"
			};

			formatted = _formatter.Format(entry);

			Assert.AreEqual(
				"10-03-2025\t15:14:51.5882\tINFO\tMobileComputer.GetDeviceId\tКод устройства: '@MINDEO-M40-D-410244015546'",
				formatted);

			entry = new LogEntry
			{
				Date = new DateOnly(2025, 3, 10),
				Time = "15:14:51.5882",
				Level = LevelEnum.WARNING,
				Method = "MobileComputer.GetDeviceId",
				Message = "Код устройства: '@MINDEO-M40-D-410244015546'"
			};

			formatted = _formatter.Format(entry);

			Assert.AreEqual(
				"10-03-2025\t15:14:51.5882\tWARN\tMobileComputer.GetDeviceId\tКод устройства: '@MINDEO-M40-D-410244015546'",
				formatted);

			entry = new LogEntry
			{
				Date = new DateOnly(2025, 3, 10),
				Time = "15:14:51.5882",
				Level = LevelEnum.WARN,
				Method = "MobileComputer.GetDeviceId",
				Message = "Код устройства: '@MINDEO-M40-D-410244015546'"
			};

			formatted = _formatter.Format(entry);

			Assert.AreEqual(
				"10-03-2025\t15:14:51.5882\tWARN\tMobileComputer.GetDeviceId\tКод устройства: '@MINDEO-M40-D-410244015546'",
				formatted);

			entry = new LogEntry
			{
				Date = new DateOnly(2025, 3, 10),
				Time = "15:14:51.5882",
				Level = LevelEnum.ERROR,
				Method = "MobileComputer.GetDeviceId",
				Message = "Код устройства: '@MINDEO-M40-D-410244015546'"
			};

			formatted = _formatter.Format(entry);

			Assert.AreEqual(
				"10-03-2025\t15:14:51.5882\tERROR\tMobileComputer.GetDeviceId\tКод устройства: '@MINDEO-M40-D-410244015546'",
				formatted);

			entry = new LogEntry
			{
				Date = new DateOnly(2025, 3, 10),
				Time = "15:14:51.5882",
				Level = LevelEnum.DEBUG,
				Method = "MobileComputer.GetDeviceId",
				Message = "Код устройства: '@MINDEO-M40-D-410244015546'"
			};

			formatted = _formatter.Format(entry);

			Assert.AreEqual(
				"10-03-2025\t15:14:51.5882\tDEBUG\tMobileComputer.GetDeviceId\tКод устройства: '@MINDEO-M40-D-410244015546'",
				formatted);
		}
	}
}
