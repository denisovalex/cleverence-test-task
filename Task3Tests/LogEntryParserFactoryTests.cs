using Task3.Parsers;

namespace Task3Tests
{
	[TestClass]
	public class LogEntryParserFactoryTests
	{
		private readonly LogEntryParserFactory _factory = new LogEntryParserFactory(new ILogEntryParser[] { new Format1Parser(), new Format2Parser() });

		[TestMethod]
		public void TryParse_Format1Entry()
		{
			var line = "10.03.2025 15:14:49.523 INFORMATION Версия программы: '3.4.0.48729'";

			var success = _factory.TryParse(line, out var result);

			Assert.IsTrue(success);
		}

		[TestMethod]
		public void TryParse_Format2Entry()
		{
			var line = "2025-03-10 15:14:51.5882|INFO|11|MobileComputer.GetDeviceId|Код устройства: '@MINDEO-M40-D-410244015546'";

			var success = _factory.TryParse(line, out var result);

			Assert.IsTrue(success);
		}

		[TestMethod]
		public void TryParse_WrongFormat()
		{
			var line = "[2025-03-10 15:14:51.5882] [INFO] [MobileComputer.GetDeviceId]";

			var success = _factory.TryParse(line, out var result);

			Assert.IsFalse(success);
			Assert.IsNull(result);
		}
	}
}
