using Task3.Formatters;
using Task3.IO;
using Task3.Parsers;

namespace Task3
{
	public class Program
	{
		public static void Main(string[] args)
		{
			if (args.Length != 2)
			{
				Console.WriteLine("Использование: <программа> <путь_к_входному_файлу> <директория_для_выходных_файлов>");
				return;
			}

			var inputFilePath = args[0];
			var outputDirectory = args[1];

			if (!File.Exists(inputFilePath))
			{
				Console.WriteLine($"Входной файл не найден: {inputFilePath}");
				return;
			}

			if (!Directory.Exists(outputDirectory))
			{
				Console.WriteLine($"Директория не найдена: {outputDirectory}");
				return;
			}

			var inputFileName = Path.GetFileNameWithoutExtension(inputFilePath);
			var outputFilePath = Path.Combine(outputDirectory, $"standardized_{inputFileName}.txt");
			var problemsFilePath = Path.Combine(outputDirectory, $"problems_{inputFileName}.txt");

			var reader = new LogEntryReader();
			var parserFactory = new LogEntryParserFactory(new ILogEntryParser[] { new Format1Parser(), new Format2Parser() });
			var formatter = new StandardLogEntryFormatter();

			var processor = new LogProcessor(reader, parserFactory, formatter);
			processor.Process(inputFilePath, outputFilePath, problemsFilePath);

			Console.WriteLine("Обработка завершена.");
		}
	}
}
