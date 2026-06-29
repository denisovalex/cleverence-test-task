namespace Task1
{
	public class Program
	{
		static void Main(string[] args)
		{
			StringCompressor compressor = new StringCompressor();
			string input;

			while (true)
			{
				Console.Write("Введите исходную строку: ");
				input = Console.ReadLine();

				if (string.IsNullOrWhiteSpace(input))
				{
					Console.WriteLine("Ошибка: строка не должна быть пустой.\n");
					continue;
				}

				if (input.Any(c => c < 'a' || c > 'z'))
				{
					Console.WriteLine("Ошибка: строка должна содержать только маленькие буквы латинского алфавита.\n");
					continue;
				}

				break;
			}

			string compressed = compressor.Compress(input);
			Console.WriteLine("Сжатая строка: " + compressed);

			string decompressed = compressor.Decompress(compressed);
			Console.WriteLine("Восстановленная строка: " + decompressed);
		}
	}
}
