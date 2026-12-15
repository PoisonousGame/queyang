using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace Klei
{
	public class RootDirectory : IFileDirectory
	{
		private string id = "StandardFS";

		public string GetID()
		{
			return id;
		}

		public string GetRoot()
		{
			return "";
		}

		public byte[] ReadBytes(string filename)
		{
			return File.ReadAllBytes(filename);
		}

		public string ReadText(string filename)
		{
			byte[] bytes = ReadBytes(filename);
			return Encoding.UTF8.GetString(bytes);
		}

		public void GetFiles(Regex re, string path, ICollection<string> result)
		{
			if (!Directory.Exists(path))
			{
				return;
			}
			string[] files = Directory.GetFiles(path);
			foreach (string text in files)
			{
				string text2 = FileSystem.Normalize(text);
				if (re.IsMatch(text2) && !Path.GetFileName(text).StartsWith("._"))
				{
					result.Add(text2);
				}
			}
		}

		public bool FileExists(string path)
		{
			return File.Exists(path);
		}

		public FileHandle FindFileHandle(string path)
		{
			if (FileExists(path))
			{
				return new FileHandle
				{
					full_path = FileSystem.Normalize(path),
					source = this
				};
			}
			return default;
		}

		public bool IsModded()
		{
			return false;
		}
	}
}
