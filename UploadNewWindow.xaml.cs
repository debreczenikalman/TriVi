using Microsoft.Win32;
using System;
using System.Collections.Generic;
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
using System.IO;
using System.Drawing;
using static System.Net.Mime.MediaTypeNames;
using System.Runtime.InteropServices.ComTypes;

namespace TriVi
{
	/// <summary>
	/// Interaction logic for UploadNew.xaml
	/// </summary>
	public partial class UploadNewWindow : Window
	{
		byte[] img;
		public UploadNewWindow()
		{
			InitializeComponent();
		}

		private void UploadImageBtn_Click(object sender, RoutedEventArgs e)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = "Image files (*.png;*.jpeg;*.jpg)|*.png;*.jpeg;*.jpg|All files (*.*)|*.*";
			openFileDialog.Title = "Select an Image File";
			openFileDialog.Multiselect = false;
			openFileDialog.ShowDialog();
			if (!string.IsNullOrEmpty(openFileDialog.FileName))
			{
				string filePath = openFileDialog.FileName;
				UploadedImageLabel.Content = filePath;

				img = File.ReadAllBytes(filePath);
				ImagePreview.Source = new BitmapImage(new Uri(filePath));
			}
		}

		private void SaveBtn_Click(object sender, RoutedEventArgs e)
		{
			QuizDescriptor quiz = new QuizDescriptor(
													NameTxtbx.Text,
													Guid.NewGuid().ToString(),
													SubjectCategoryTxtbx.Text,
													TagsTxtbx.Text,
													SolutionsTxtbx.Text,
													img
													);

			if (!quiz.IsValid())
			{
				SavedLabel.Content = "Error: Please fill in all fields and upload an image!";
			}
			else
			{
				if (quiz.SaveToFile())
				{
					SavedLabel.Content = "Saved! You can exit safely now, modify the content, in case you missed something or add a new page (just delete the leftover informations)";
				}
				else
				{
					SavedLabel.Content = "Saving failed";
				}
			}
		}
	}
}
