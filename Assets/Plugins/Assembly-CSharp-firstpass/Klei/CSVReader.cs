using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Klei
{
	public class CSVReader
	{
		private struct ParseWorkItem : IWorkItem<object>
		{
			public string line;

			public string[] row;

			public void Run(object shared_data, int threadIndex)
			{
				row = SplitCsvLine(line);
			}
		}

		private static Regex regex = new Regex("(((?<x>(?=[,\\r\\n]+))|\"(?<x>([^\"]|\"\")+)\"|(?<x>[^,\\r\\n]+)),?)", RegexOptions.ExplicitCapture);

		public static void DebugOutputGrid(string[,] grid)
		{
			string text = "";
			for (int i = 0; i < grid.GetUpperBound(1); i++)
			{
				for (int j = 0; j < grid.GetUpperBound(0); j++)
				{
					text += grid[j, i];
					text += "|";
				}
				text += "\n";
			}
			Debug.Log(text);
		}

		public static string[,] SplitCsvGrid(string csvText, string csv_name)
		{
			string[] array = csvText.Split('\n', '\r');
			List<string> list = new List<string>();
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (text.Length != 0 && !text.StartsWith("#"))
				{
					list.Add(text);
				}
			}
			List<string> list2 = new List<string>();
			for (int j = 0; j < list.Count; j++)
			{
				string text2 = list[j];
				int num = 0;
				for (int k = 0; k < text2.Length; k++)
				{
					if (text2[k] == '"')
					{
						num++;
					}
				}
				if (num % 2 == 1)
				{
					text2 = list[j] + "\n" + list[j + 1];
					list[j + 1] = text2;
				}
				else
				{
					list2.Add(text2);
				}
			}
			list2.RemoveAll((string x) => x.StartsWith("#"));
			string[][] array3 = new string[list2.Count][];
			for (int num2 = 0; num2 < list2.Count; num2++)
			{
				array3[num2] = SplitCsvLine(list2[num2]);
			}
			int num3 = 0;
			for (int num4 = 0; num4 < array3.Length; num4++)
			{
				num3 = Mathf.Max(num3, array3[num4].Length);
			}
			string[,] array4 = new string[num3 + 1, array3.Length + 1];
			for (int num5 = 0; num5 < array3.Length; num5++)
			{
				string[] array5 = array3[num5];
				for (int num6 = 0; num6 < array5.Length; num6++)
				{
					array4[num6, num5] = array5[num6];
					array4[num6, num5] = array4[num6, num5].Replace("\"\"", "\"");
				}
			}
			return array4;
		}

		public static string[] SplitCsvLine(string line)
		{
			line = line.Replace("\n\n", "\n");
			return (from Match m in regex.Matches(line)
				select m.Groups[1].Value).ToArray();
		}
	}
}
