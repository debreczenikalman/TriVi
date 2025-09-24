using Microsoft.Win32;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace TriVi
{
	/// <summary>
	/// Interaction logic for EditQuiz.xaml
	/// </summary>
	public partial class EditQuiz : Window
	{
		QuizDescriptor selected;
		public EditQuiz()
		{
			InitializeComponent();
		}

		private void SelectFileToCheckBtn_Click(object sender, RoutedEventArgs e)
		{
			ErrorLabel.Content = "";
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = "JSON files (*." + QuizDescriptor.fileExt + ")|*" + QuizDescriptor.fileExt + "|All files (*.*)|*.*";
			openFileDialog.Title = "Select a JSON Quiz File";
			openFileDialog.Multiselect = false;
			openFileDialog.InitialDirectory = System.IO.Path.GetFullPath(QuizDescriptor.filePath);
			openFileDialog.ShowDialog();
			if (!string.IsNullOrEmpty(openFileDialog.FileName))
			{
				try
				{
					selected = QuizDescriptor.FromJson(System.IO.File.ReadAllText(openFileDialog.FileName));
					if (selected != null)
					{
						if (!selected.IsValid())
						{
							throw new Exception("Quiz is not valid. Some fields are named wrongly, missing or empty.");
						}
						NameLabel.Content = selected.QuizName;
						SubjectLabel.Text = selected.QuizSubject;
						TagsLabel.Text = string.Join("; ", selected.QuizTags);
						SolutionsLabel.Text = string.Join("\r", selected.QuizSolutions);
						if (!string.IsNullOrEmpty(selected.QuizImageB64))
						{
							byte[] img = Convert.FromBase64String(selected.QuizImageB64);
							using (MemoryStream ms = new System.IO.MemoryStream(img))
							{
								BitmapImage image = new BitmapImage();
								image.BeginInit();
								image.CacheOption = BitmapCacheOption.OnLoad;
								image.StreamSource = ms;
								image.EndInit();
								ImagePreview.Source = image;
							}
						}
						else
						{
							throw new Exception("Quiz image is incorrect.");
						}
					}
					else
					{
						throw new Exception("Quiz can't be loaded.");
					}
				}
				catch (Exception ex)
				{
					ErrorLabel.Content = "Error loading quiz: " + ex.Message;
				}
			}
		}

		private void SaveContentBtn_Click(object sender, RoutedEventArgs e)
		{
			selected = new QuizDescriptor(
										NameLabel.Content.ToString(),
										selected.QuizGuid,
										SubjectLabel.Text,
										TagsLabel.Text,
										SolutionsLabel.Text,
										selected.QuizImageB64
										);
			if (!selected.IsValid())
			{
				ErrorLabel.Content = "Error: Please fill in all fields and upload an image!";
				return;
			}
			else
			{
				selected.OverrideFile();
				ErrorLabel.Content = "Quiz modified!";
			}
		}
	}
}
