using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.Win32;

namespace HashCalculator
{
    public partial class MainWindow : Window
    {
        public MainWindow() => InitializeComponent();

        private async void SelectFile_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            if (openFileDialog.ShowDialog() == true)
            {
                string filePath = openFileDialog.FileName;
                txtFilePath.Text = filePath;
                pbStatus.Visibility = Visibility.Visible;

                try
                {
                    var results = await CalculateAllHashesAsync(filePath);
                    dgHashes.ItemsSource = results;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Eroare: {ex.Message}");
                }
                finally
                {
                    pbStatus.Visibility = Visibility.Hidden;
                }
            }
        }

        private async Task<List<HashResult>> CalculateAllHashesAsync(string path)
        {
            return await Task.Run(() =>
            {
                var list = new List<HashResult>();
                byte[] fileBytes = File.ReadAllBytes(path);

                // Listă cu toți algoritmii ceruți
                list.Add(new HashResult("MD5", ComputeHash(MD5.Create(), fileBytes)));
                list.Add(new HashResult("SHA1", ComputeHash(SHA1.Create(), fileBytes)));
                list.Add(new HashResult("SHA256", ComputeHash(SHA256.Create(), fileBytes)));
                list.Add(new HashResult("SHA384", ComputeHash(SHA384.Create(), fileBytes)));
                list.Add(new HashResult("SHA512", ComputeHash(SHA512.Create(), fileBytes)));

                // SHA3
                if (SHA3_256.IsSupported)
                {
                    list.Add(new HashResult("SHA3_256", ComputeHash(SHA3_256.Create(), fileBytes)));
                    list.Add(new HashResult("SHA3_384", ComputeHash(SHA3_384.Create(), fileBytes)));
                    list.Add(new HashResult("SHA3_512", ComputeHash(SHA3_512.Create(), fileBytes)));
                }


                return list;
            });
        }

        private string ComputeHash(HashAlgorithm algorithm, byte[] data)
        {
            using (algorithm)
            {
                byte[] hashBytes = algorithm.ComputeHash(data);
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes)
                    sb.Append(b.ToString("x2")); // Format Hexazecimal
                return sb.ToString().ToUpper();
            }
        }
    }

    public class HashResult
    {
        public string Name { get; set; }
        public string Hash { get; set; }
        public HashResult(string name, string hash) { Name = name; Hash = hash; }
    }
}