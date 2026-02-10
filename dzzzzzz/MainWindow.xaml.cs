using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace dzzzzzz
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            OutputTextBox.Text = "Готово к выполнению команды. Нажмите кнопку для запуска cmd.exe и выполнения команды dir.";
        }

        private async void ExecuteCommandButton_Click(object sender, RoutedEventArgs e)
        {
            ExecuteCommandButton.IsEnabled = false;
            OutputTextBox.Text = "Запуск cmd.exe...\n";

            try
            {
                await Task.Run(() =>
                {
                    System.Diagnostics.ProcessStartInfo processStartInfo = new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = "cmd.exe",
                        RedirectStandardInput = true,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        UseShellExecute = false,
                        CreateNoWindow = true,
                        StandardOutputEncoding = System.Text.Encoding.GetEncoding(866)
                    };

                    System.Diagnostics.Process process = new System.Diagnostics.Process
                    {
                        StartInfo = processStartInfo
                    };

                    System.Text.StringBuilder output = new System.Text.StringBuilder();
                    System.Text.StringBuilder error = new System.Text.StringBuilder();

                    process.OutputDataReceived += (sender, e) =>
                    {
                        if (!string.IsNullOrEmpty(e.Data))
                        {
                            output.AppendLine(e.Data);

                            Dispatcher.Invoke(() =>
                            {
                                OutputTextBox.Text += e.Data + "\n";
                                OutputTextBox.ScrollToEnd();
                            });
                        }
                    };

                    process.ErrorDataReceived += (sender, e) =>
                    {
                        if (!string.IsNullOrEmpty(e.Data))
                        {
                            error.AppendLine(e.Data);

                            Dispatcher.Invoke(() =>
                            {
                                OutputTextBox.Text += "[ERROR] " + e.Data + "\n";
                                OutputTextBox.ScrollToEnd();
                            });
                        }
                    };

                    process.Start();

                    Dispatcher.Invoke(() =>
                    {
                        OutputTextBox.Text += "Процесс запущен. Отправка команды dir...\n";
                    });

                    process.BeginOutputReadLine();
                    process.BeginErrorReadLine();

                    using (System.IO.StreamWriter writer = process.StandardInput)
                    {
                        writer.WriteLine("dir");
                        writer.WriteLine("exit"); 
                    }

                    process.WaitForExit();

                    Dispatcher.Invoke(() =>
                    {
                        OutputTextBox.Text += $"\nПроцесс завершен с кодом: {process.ExitCode}\n";
                        ExecuteCommandButton.IsEnabled = true;
                    });

                    process.Close();
                });
            }
            catch (Exception ex)
            {
                Dispatcher.Invoke(() =>
                {
                    OutputTextBox.Text += $"\nОшибка: {ex.Message}\n";
                    OutputTextBox.Text += $"StackTrace: {ex.StackTrace}\n";
                    ExecuteCommandButton.IsEnabled = true;
                });
            }
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e)
        {
            OutputTextBox.Text = "";
        }
    }
}
