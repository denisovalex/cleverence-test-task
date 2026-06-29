using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1
{
	public class StringCompressor
	{
		public string Compress(string input)
		{
			if (string.IsNullOrEmpty(input))
				return input;

			StringBuilder result = new StringBuilder();

			char currentChar = input[0];
			int count = 1;

			for (int i = 1; i < input.Length; i++)
			{
				if (input[i] == currentChar)
				{
					count++;
				}
				else
				{
					result.Append(currentChar);

					if (count > 1)
						result.Append(count);

					currentChar = input[i];
					count = 1;
				}
			}

			result.Append(currentChar);

			if (count > 1)
				result.Append(count);

			return result.ToString();
		}

		public string Decompress(string input)
		{
			if (string.IsNullOrEmpty(input))
				return input;

			StringBuilder result = new StringBuilder();

			int i = 0;

			while (i < input.Length)
			{
				char currentChar = input[i];
				i++;

				StringBuilder number = new StringBuilder();

				while (i < input.Length && char.IsDigit(input[i]))
				{
					number.Append(input[i]);
					i++;
				}

				int count = number.Length > 0 ? int.Parse(number.ToString()) : 1;

				result.Append(new string(currentChar, count));
			}

			return result.ToString();
		}
	}

}
