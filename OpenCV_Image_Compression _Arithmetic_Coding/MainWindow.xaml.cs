using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using OpenCvSharp;
using Microsoft.Win32;

namespace OpenCV_Image_Compression__Arithmetic_Coding
{
    public partial class MainWindow : System.Windows.Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BTN_Compress_Click(object sender, RoutedEventArgs e)
        {
            // Open a file dialog for a single image
            OpenFileDialog openFileDialog = new OpenFileDialog
            {
                Filter = "Image files (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp",
                Multiselect = false
            };

            if (openFileDialog.ShowDialog() != true)
            {
                TXTB_Output.Text = "No image selected.";
                return;
            }

            string path = openFileDialog.FileName;
            List<byte> allBytes = new List<byte>();

            Mat img = Cv2.ImRead(path, ImreadModes.Grayscale);
            if (img.Empty())
            {
                TXTB_Output.Text = "Error: Image " + path + " could not be loaded.";
                return;
            }

            byte[] pixels = img.AsSpan<byte>().ToArray();
            allBytes.AddRange(pixels);

            if (allBytes.Count == 0)
            {
                TXTB_Output.Text = "Error: No image data loaded.";
                return;
            }

            Dictionary<byte, int> freqs = allBytes
                .GroupBy(pixelValue => pixelValue)
                .ToDictionary(group => group.Key, group => group.Count());

            ArithmeticCoder coder = new ArithmeticCoder(freqs);
            double encodedValue = coder.Encode(allBytes);

            TXTB_Output.Text = "Encoded value: " + encodedValue + "\n"
                             + "Original pixel count: " + allBytes.Count + "\n"
                             + "Number of unique values: " + freqs.Count;
        }
    }
}
