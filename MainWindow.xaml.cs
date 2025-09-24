using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;

namespace TriVi
{
	/// <summary>
	/// Interaction logic for MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window
	{
		public MainWindow()
		{
			InitializeComponent();
		}

		private void UploadNewBtn_Click(object sender, RoutedEventArgs e)
		{
			UploadNewWindow uploadWindow = new UploadNewWindow();
			uploadWindow.Owner = this;
			uploadWindow.Show();
		}

		private void EditQuizBtn_Click(object sender, RoutedEventArgs e)
		{
			EditQuiz checkWindow = new EditQuiz();
			checkWindow.Owner = this;
			checkWindow.Show();
		}

		private void PracticeBtn_Click(object sender, RoutedEventArgs e)
		{
			Practice practiceWindow = new Practice();
			practiceWindow.Owner = this;
			practiceWindow.Show();
		}
	}
}