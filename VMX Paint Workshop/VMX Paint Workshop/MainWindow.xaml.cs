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
using System.Windows.Navigation;
using static VMX_Paint_Workshop.Utilities;
using static VMX_Paint_Workshop.PaintHandler.PaintImporter;
using static VMX_Paint_Workshop.PaintHandler.PaintSharing;
using VMX_Paint_Workshop.PaintHandler;
using System.IO;
using Microsoft.Win32;

namespace VMX_Paint_Workshop
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            if (!CheckVMXPath())
            {
                MessageBox.Show("VMX path not found, please run VMX atleast once before opening this!");
                Environment.Exit(0);
            }
        }

        private void Border_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (Mouse.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }

        private void Grid_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (Mouse.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Environment.Exit(0);
        }

        private void Minimize_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        public static string selectedSavePaint = string.Empty;
        private void BMX_Click(object sender, RoutedEventArgs e)
        {
            selectedSavePaint = "bmx";
            SelectedPaint.Text = "Selected: BMX";
        }

        private void MTB_Click(object sender, RoutedEventArgs e)
        {
            selectedSavePaint = "mtb";
            SelectedPaint.Text = "Selected: MTB";
        }

        private void Scooter_Click(object sender, RoutedEventArgs e)
        {
            selectedSavePaint = "sct";
            SelectedPaint.Text = "Selected: Scooter";
        }

        private void ImportPaint_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "ZIP files (*.zip)|*.zip";
            dlg.Title = "Select a ZIP file";

            bool? result = dlg.ShowDialog();

            if (result == true)
            {
                string selectedFile = dlg.FileName;

                PaintImporter.ImportPaint(selectedFile);
            }
        }

        private void SavePaint_Click(object sender, RoutedEventArgs e)
        {
            PaintSharing.SavePaint(PaintName.Text, Path.Combine("Paint", PaintName.Text));
        }
    }
}
