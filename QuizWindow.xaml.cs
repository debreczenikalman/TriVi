using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace TriVi
{
	/// <summary>
	/// Interaction logic for QuizWindow.xaml
	/// </summary>
	public partial class QuizWindow : Window
	{
		List<QuizDescriptor> quizes;
		Dictionary<QuizDescriptor, List<bool>> attemptedQuestons;
		QuizDescriptor currentQuiz;
		int answerIndex;
		Random random;

		public int TotalQuestions { get { return quizes.Sum(x => x.QuizSolutions.Count()); } }

		public int QuestionsToAsk { get; set; }

		public int AskedQuestionsCount { get; private set; }

		public int CorrectAnswers { get; private set; }


		public QuizWindow(List<QuizDescriptor> quizes)
		{
			random = new Random();
			AskedQuestionsCount = 0;
			CorrectAnswers = 0;
			this.quizes = quizes;
			if (this.quizes != null)
			{
				attemptedQuestons = new Dictionary<QuizDescriptor, List<bool>>(this.quizes.Count);
				for (int i = 0; i < this.quizes.Count; i++)
				{
					attemptedQuestons[this.quizes[i]] = new List<bool>(new bool[this.quizes[i].QuizSolutions.Count]);
				}
			}
			InitializeComponent();
			NumberOfQuizesLabel.Content = this.quizes.Count.ToString();
			NumberOfQuestionsLabel.Content = TotalQuestions.ToString();
		}

		private void StartPracticeBtn_Click(object sender, RoutedEventArgs e)
		{

			try
			{
				QuestionsToAsk = int.Parse(NumberOfQuestions.Text);
				if (QuestionsToAsk < 1 || QuestionsToAsk > TotalQuestions)
				{
					MessageBox.Show($"Invalid number of questions. Please enter a number between 1 and {TotalQuestions}.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
					return;
				}
			}
			catch (Exception)
			{
				MessageBox.Show("Invalid number of questions. Please enter a valid integer.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
				return;
			}
			NumberOfQuestions.IsEnabled = false;
			QuestionNumberLabel.IsEnabled = true;
			ImagePreview.IsEnabled = true;
			AnswerTxtBox.IsEnabled = true;
			AnswerLabel.IsEnabled = true;
			AnswerBtn.IsEnabled = true;
			StartPracticeBtn.IsEnabled = false;
			LoadNextQuestion();
		}

		private void CheckAnswer()
		{
			string answer = AnswerTxtBox.Text.Trim();
			if (string.IsNullOrEmpty(answer))
			{
				MessageBox.Show("Please enter an answer.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
				return;
			}
			AskedQuestionsCount++;

			if (answer.ToLower() == currentQuiz.QuizSolutions[answerIndex].ToLower())
			{
				CorrectAnswers++;
				MessageBox.Show("Correct!", "Result", MessageBoxButton.OK, MessageBoxImage.Information);
			}
			else
			{
				MessageBox.Show($"Incorrect! The correct answer was: {currentQuiz.QuizSolutions[answerIndex]}", "Result", MessageBoxButton.OK, MessageBoxImage.Information);
			}
			if (QuestionsToAsk <= AskedQuestionsCount)
			{
				ImagePreview.IsEnabled = false;
				QuestionNumberLabel.IsEnabled = false;
				ImagePreview.Source = null;
				AnswerTxtBox.IsEnabled = false;
				AnswerLabel.IsEnabled = false;
				AnswerBtn.IsEnabled = false;
				ResultsLabel.Content = "Results: " + CorrectAnswers + " out of " + AskedQuestionsCount + " correct.";
				MessageBox.Show($"Quiz complete!", "Quiz Complete", MessageBoxButton.OK, MessageBoxImage.Information);
				return;
			}
			LoadNextQuestion();
		}

		private void LoadNextQuestion()
		{
			int quizNo;
			AnswerTxtBox.Text = "";
			do
			{
				quizNo = random.Next(0, quizes.Count);
			} while (!attemptedQuestons[quizes[quizNo]].Contains(false));

			do
			{
				answerIndex = random.Next(0, quizes[quizNo].QuizSolutions.Count);
			} while (attemptedQuestons[quizes[quizNo]][answerIndex]);

			currentQuiz = quizes[quizNo];
			attemptedQuestons[quizes[quizNo]][answerIndex] = true;

			QuestionNumberLabel.Content = "What is number " + (answerIndex + 1) + "?";

			byte[] img = Convert.FromBase64String(currentQuiz.QuizImageB64);
			using (System.IO.MemoryStream ms = new System.IO.MemoryStream(img))
			{
				BitmapImage image = new BitmapImage();
				image.BeginInit();
				image.CacheOption = BitmapCacheOption.OnLoad;
				image.StreamSource = ms;
				image.EndInit();
				ImagePreview.Source = image;
			}
		}

		private void AnswerBtn_Click(object sender, RoutedEventArgs e)
		{
			CheckAnswer();
		}

		private void AnswerTxtBox_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Key == Key.Enter)
			{
				CheckAnswer();
			}
		}
	}
}
