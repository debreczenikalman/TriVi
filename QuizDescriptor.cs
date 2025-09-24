using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace TriVi
{
	public class QuizDescriptor
	{
		public static string filePath = "./Quizes/";
		public static string fileExt = ".json";
		public QuizDescriptor() { }

		public QuizDescriptor(string name, string guid, string subject, string tags, string solutions, byte[] image)
		{
			this.QuizName = name;
			if (string.IsNullOrEmpty(guid))
			{
				this.QuizGuid = Guid.NewGuid().ToString();
			}
			else
			{
				this.QuizGuid = guid;
			}

			this.QuizSubject = subject;
			this.QuizTags = tags.Split(';').Select(x => x.Trim()).ToList();
			this.QuizSolutions = solutions.Split('\r').Select(x => x.Trim()).ToList();
			this.QuizImageB64 = Convert.ToBase64String(image);
		}

		public QuizDescriptor(string name, string guid, string subject, string tags, string solutions, string imageB64)
		{
			this.QuizName = name;
			if (string.IsNullOrEmpty(guid))
			{
				this.QuizGuid = Guid.NewGuid().ToString();
			}
			else
			{
				this.QuizGuid = guid;
			}

			this.QuizSubject = subject;
			this.QuizTags = tags.Split(';').Select(x => x.Trim()).ToList();
			this.QuizSolutions = solutions.Split('\r').Select(x => x.Trim()).ToList();
			this.QuizImageB64 = imageB64;
		}

		public string QuizName { get; set; }

		public string QuizGuid { get; set; }

		public string QuizSubject { get; set; }

		public List<string> QuizTags { get; set; }

		public List<string> QuizSolutions { get; set; }

		public string QuizImageB64 { get; set; }

		public string ToJson()
		{
			return JsonConvert.SerializeObject(this);
		}

		public static QuizDescriptor FromJson(string json)
		{
			return JsonConvert.DeserializeObject<QuizDescriptor>(json);
		}

		public bool IsValid()
		{
			return QuizName != null &&
				   QuizGuid != null &&
				   QuizSubject != null &&
				   QuizTags != null && QuizTags.Count > 0 &&
				   QuizSolutions != null && QuizSolutions.Count > 0 &&
				   QuizImageB64 != null;
		}

		public bool SaveToFile()
		{
			string json = this.ToJson();

			Directory.CreateDirectory(filePath + this.QuizSubject.ToLower() + "/");
			string actualFile = QuizDescriptor.filePath + this.QuizSubject.ToLower() + "/" + this.QuizName + fileExt;
			if (File.Exists(actualFile))
			{
				MessageBoxResult result = MessageBox.Show("A quiz with this name already exists in this subject. Do you want to overwrite it?", "Quiz Exists", System.Windows.MessageBoxButton.YesNo, System.Windows.MessageBoxImage.Warning);
				if (result == MessageBoxResult.No || result == MessageBoxResult.None || result == MessageBoxResult.Cancel)
				{
					return false;
				}
			}
			File.WriteAllText(actualFile, json);
			return true;
		}

		public void OverrideFile()
		{
			string json = this.ToJson();

			Directory.CreateDirectory(filePath + this.QuizSubject + "/");
			string actualFile = QuizDescriptor.filePath + this.QuizSubject + "/" + this.QuizName + fileExt;
			File.WriteAllText(actualFile, json);
		}

		public byte[] GetImageBytes()
		{
			return Convert.FromBase64String(this.QuizImageB64);
		}
	}
}
