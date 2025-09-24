using Microsoft.Win32;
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
	/// Interaction logic for Practice.xaml
	/// </summary>
	public partial class Practice : Window
	{
		Dictionary<string, List<QuizDescriptor>> quizes;

		List<string> unusedTags;
		List<string> usedTags;
		public Practice()
		{
			unusedTags = new List<string>();
			usedTags = new List<string>();
			quizes = new Dictionary<string, List<QuizDescriptor>>();
			if (Directory.Exists(System.IO.Path.GetFullPath(QuizDescriptor.filePath)))
			{
				Directory.GetDirectories(System.IO.Path.GetFullPath(QuizDescriptor.filePath)).ToList().ForEach(dir =>
				{
					string subject = dir.Split('\\').Last();
					quizes[subject] = new List<QuizDescriptor>();
					Directory.GetFiles(dir, "*" + QuizDescriptor.fileExt).ToList().ForEach(file =>
					{
						try
						{
							QuizDescriptor qd = QuizDescriptor.FromJson(File.ReadAllText(file));
							if (qd != null && qd.IsValid())
							{
								quizes[subject].Add(qd);
							}
						}
						catch { }
					});
				});
			}
			InitializeComponent();
			UnusedTagsList.ItemsSource = unusedTags;
			UsedTagsList.ItemsSource = usedTags;
			SubjectCmbbx.ItemsSource = quizes.Keys;
		}

		private void SubjectCmbbx_SelectionChanged(object sender, SelectionChangedEventArgs e)
		{
			unusedTags = quizes[SubjectCmbbx.SelectedItem.ToString()].SelectMany(x => x.QuizTags).Distinct().ToList();
			UnusedTagsList.ItemsSource = unusedTags;
			usedTags.Clear();
			UsedTagsList.ItemsSource = usedTags;
		}

		private void SelectSpecificBtn_Click(object sender, RoutedEventArgs e)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = "JSON files (*." + QuizDescriptor.fileExt + ")|*" + QuizDescriptor.fileExt + "|All files (*.*)|*.*";
			openFileDialog.Title = "Select a JSON Quiz File";
			openFileDialog.Multiselect = true;
			openFileDialog.InitialDirectory = System.IO.Path.GetFullPath(QuizDescriptor.filePath);
			openFileDialog.ShowDialog();
			if (!string.IsNullOrEmpty(openFileDialog.FileName))
			{
				try
				{
					List<QuizDescriptor> selected = new List<QuizDescriptor>();
					foreach (var file in openFileDialog.FileNames)
					{
						QuizDescriptor qd = QuizDescriptor.FromJson(System.IO.File.ReadAllText(file));
						if (qd != null && qd.IsValid())
						{
							selected.Add(qd);
						}
					}
					if (selected.Count > 0)
					{
						QuizWindow qw = new QuizWindow(selected);
						qw.ShowDialog();
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show("Error loading quiz files: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
				}
			}
		}

		private void StartQuizBtn_Click(object sender, RoutedEventArgs e)
		{
			string subject = SubjectCmbbx.SelectedItem.ToString();
			if (usedTags.Count() == 0)
			{
				MessageBox.Show("No tags are selected. Please select at least one", "Select tags!", MessageBoxButton.OK, MessageBoxImage.Warning);
				return;
			}
			List<QuizDescriptor> selectedQuizes;

			selectedQuizes = quizes[subject].Where(x => x.QuizTags.Any(tag => usedTags.Contains(tag))).ToList();

			if (selectedQuizes.Count == 0)
			{
				MessageBox.Show("No quizzes found for the selected subject and tags.", "No Quizzes", MessageBoxButton.OK, MessageBoxImage.Warning);
				return;
			}
			QuizWindow qw = new QuizWindow(selectedQuizes);
			qw.ShowDialog();
		}

		private void AddSelectionBtn_Click(object sender, RoutedEventArgs e)
		{
			List<string> selected = UnusedTagsList.SelectedItems.Cast<string>().ToList();

			if (selected.Count() > 0)
			{
				usedTags.AddRange(selected);
				foreach (string tag in selected)
				{
					unusedTags.Remove(tag);
				}
				UnusedTagsList.ItemsSource = null;
				UnusedTagsList.ItemsSource = unusedTags;
				UsedTagsList.ItemsSource = null;
				UsedTagsList.ItemsSource = usedTags;
			}
		}

		private void RemoveSelectionBtn_Click(object sender, RoutedEventArgs e)
		{
			List<string> selected = UsedTagsList.SelectedItems.Cast<string>().ToList();

			if (selected.Count() > 0)
			{
				unusedTags.AddRange(selected);
				foreach (string tag in selected)
				{
					usedTags.Remove(tag);
				}
				UnusedTagsList.ItemsSource = null;
				UnusedTagsList.ItemsSource = unusedTags;
				UsedTagsList.ItemsSource = null;
				UsedTagsList.ItemsSource = usedTags;
			}
		}
	}
}
