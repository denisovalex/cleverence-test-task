using Task3.DTO;
using Task3.Parsers;

namespace Task3Tests
{
	[TestClass]
	public class Format2ParserTests
	{
		private readonly Format2Parser _parser = new();

		[TestMethod]
		public void TryParse_ValidEntryFull()
		{
			var line = "2025-03-10 15:14:51.5882|INFO|11|MobileComputer.GetDeviceId|Код устройства: '@MINDEO-M40-D-410244015546'";

			var success = _parser.TryParse(line, out var result);

			Assert.IsTrue(success);
			Assert.AreEqual(new DateOnly(2025, 3, 10), result.Date);
			Assert.AreEqual("15:14:51.5882", result.Time);
			Assert.AreEqual(LevelEnum.INFO, result.Level);
			Assert.AreEqual("MobileComputer.GetDeviceId", result.Method);
			Assert.AreEqual("Код устройства: '@MINDEO-M40-D-410244015546'", result.Message);
		}

		[TestMethod]
		public void TryParse_ValidEntryEmptyMethod()
		{
			var line = "2025-03-10 15:14:51.5882|INFO|11||Код устройства: '@MINDEO-M40-D-410244015546'";

			var success = _parser.TryParse(line, out var result);

			Assert.IsTrue(success);
			Assert.IsNull(result.Method);
		}

		[TestMethod]
		public void TryParse_ValidEntryEmptyMessage()
		{
			var line = "2025-03-10 15:14:51.5882|INFO|11|MobileComputer.GetDeviceId|";

			var success = _parser.TryParse(line, out var result);

			Assert.IsTrue(success);
			Assert.AreEqual(string.Empty, result.Message);
		}

		[TestMethod]
		public void TryParse_WrongFormat1()
		{
			var line = "2025-03-10 15:14:51.5882|11|MobileComputer.GetDeviceId|Код устройства: '@MINDEO-M40-D-410244015546'";

			var success = _parser.TryParse(line, out var result);

			Assert.IsFalse(success);
			Assert.IsNull(result);
		}

		[TestMethod]
		public void TryParse_WrongFormat2()
		{
			var line = "2025-03-10 15:14:51.5882 INFO 11 MobileComputer.GetDeviceId Код устройства: '@MINDEO-M40-D-410244015546'";

			var success = _parser.TryParse(line, out var result);

			Assert.IsFalse(success);
			Assert.IsNull(result);
		}

		[TestMethod]
		public void TryParse_InvalidLevel()
		{
			var line = "2025-03-10 15:14:51.5882|ABC|11|MobileComputer.GetDeviceId|Код устройства: '@MINDEO-M40-D-410244015546'";

			var success = _parser.TryParse(line, out var result);

			Assert.IsFalse(success);
			Assert.IsNull(result);
		}

		[TestMethod]
		public void TryParse_InvalidDate()
		{
			var line = "ABC 15:14:51.5882|INFO|11|MobileComputer.GetDeviceId|Код устройства: '@MINDEO-M40-D-410244015546'";

			var success = _parser.TryParse(line, out var result);

			Assert.IsFalse(success);
			Assert.IsNull(result);
		}

		[TestMethod]
		public void TryParse_InvalidTime()
		{
			var line = "2025-03-10 ABC|INFO|11|MobileComputer.GetDeviceId|Код устройства: '@MINDEO-M40-D-410244015546'";

			var success = _parser.TryParse(line, out var result);

			Assert.IsFalse(success);
			Assert.IsNull(result);
		}
	}
}
