using Task3.DTO;
using Task3.Parsers;

namespace Task3Tests
{
	[TestClass]
	public class Format1ParserTests
	{
		private readonly Format1Parser _parser = new();

		[TestMethod]
		public void TryParse_ValidEntryFull()
		{
			var line = "10.03.2025 15:14:49.523 INFORMATION Версия программы: '3.4.0.48729'";

			var success = _parser.TryParse(line, out var result);

			Assert.IsTrue(success);
			Assert.AreEqual(new DateOnly(2025, 3, 10), result.Date);
			Assert.AreEqual("15:14:49.523", result.Time);
			Assert.AreEqual(LevelEnum.INFORMATION, result.Level);
			Assert.IsNull(result.Method);
			Assert.AreEqual("Версия программы: '3.4.0.48729'", result.Message);
		}

		[TestMethod]
		public void TryParse_ValidEntryEmptyMessage()
		{
			var line = "10.03.2025 15:14:49.523 INFORMATION ";

			var success = _parser.TryParse(line, out var result);

			Assert.IsTrue(success);
			Assert.AreEqual(string.Empty, result.Message);
		}

		[TestMethod]
		public void TryParse_WrongFormat1()
		{
			var line = "10.03.2025 15:14:49.523 INFORMATION";

			var success = _parser.TryParse(line, out var result);

			Assert.IsFalse(success);
			Assert.IsNull(result);
		}


		[TestMethod]
		public void TryParse_WrongFormat2()
		{
			var line = "10.03.2025|15:14:49.523|INFORMATION|Версия программы: '3.4.0.48729'";

			var success = _parser.TryParse(line, out var result);

			Assert.IsFalse(success);
		}

		[TestMethod]
		public void TryParse_InvalidLevel()
		{
			var line = "10.03.2025 15:14:49.523 ABC Версия программы: '3.4.0.48729'";

			var success = _parser.TryParse(line, out var result);

			Assert.IsFalse(success);
			Assert.IsNull(result);
		}

		[TestMethod]
		public void TryParse_InvalidDate()
		{
			var line = "ABC 15:14:49.523 INFORMATION Версия программы: '3.4.0.48729'";

			var success = _parser.TryParse(line, out var result);

			Assert.IsFalse(success);
			Assert.IsNull(result);
		}

		[TestMethod]
		public void TryParse_InvalidTime()
		{
			var line = "10.03.2025 ABC INFORMATION Версия программы: '3.4.0.48729'";

			var success = _parser.TryParse(line, out var result);

			Assert.IsFalse(success);
			Assert.IsNull(result);
		}
	}
}
