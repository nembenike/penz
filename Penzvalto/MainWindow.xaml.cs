using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Penzvalto
{
	public partial class MainWindow : Window
	{
		private readonly decimal EURRate = 380.0m;
		private readonly decimal USDRate = 350.0m;
		private readonly decimal GBPRate = 430.0m;

		public MainWindow()
		{
			InitializeComponent();
		}

		private void ConvertButton_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				decimal hufAmount = Convert.ToDecimal(AmountTextBox.Text);
				bool isReverse = ReverseCheckBox.IsChecked == true;
				string resultText = string.Empty;
				decimal result = 0;

				string[] currencies = { "EUR", "USD", "GBP" };
				foreach (var currency in currencies)
				{
					if (isReverse)
					{
						result = currency switch
						{
							"EUR" => hufAmount * EURRate,
							"USD" => hufAmount * USDRate,
							"GBP" => hufAmount * GBPRate,
							_ => result
						};

						if (ServiceFeeCheckBox.IsChecked == true)
						{
							result *= 0.95m;
						}

						resultText += $"{hufAmount} {currency} = {result} HUF\n";
					}
					else
					{
						result = currency switch
						{
							"EUR" => hufAmount / EURRate,
							"USD" => hufAmount / USDRate,
							"GBP" => hufAmount / GBPRate,
							_ => result
						};

						if (ServiceFeeCheckBox.IsChecked == true)
						{
							result *= 0.95m;
						}

						resultText += $"{hufAmount} HUF = {result} {currency}\n";
					}
				}

				ResultTextBlock.Text = resultText;
				ConversionHistoryListBox.Items.Add(resultText);
			}
			catch (FormatException)
			{
				MessageBox.Show("Adj meg számot!");
			}
		}

		private void ClearButton_Click(object sender, RoutedEventArgs e)
		{
			AmountTextBox.Clear();
			ResultTextBlock.Text = string.Empty;
			ConversionHistoryListBox.Items.Clear();
			PlaceholderText.Visibility = Visibility.Visible;
		}

		private void AmountTextBox_TextChanged(object sender, TextChangedEventArgs e)
		{
			PlaceholderText.Visibility = string.IsNullOrEmpty(AmountTextBox.Text) ? Visibility.Visible : Visibility.Collapsed;
		}

		private void Window_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Key == Key.Enter)
			{
				ConvertButton_Click(sender, e);
			}
			else if (e.Key == Key.Escape)
			{
				ClearButton_Click(sender, e);
			}
		}
	}
}
