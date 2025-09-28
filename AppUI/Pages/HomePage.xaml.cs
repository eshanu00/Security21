using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using Microsoft.Win32;

namespace AppUI.Pages
{
    public partial class HomePage : Page
    {
        private List<ImageFile> _selectedFiles = new List<ImageFile>();
        private readonly string _saveDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Data", "Faces", "AuthorizedUser");

        public HomePage() {
            InitializeComponent();
            IsDirectoryExists();
        }

        private void IsDirectoryExists() {
            try {
                if (!Directory.Exists(_saveDirectory)) {
                    Directory.CreateDirectory(_saveDirectory);
                }
            }
            catch (Exception ex) {
                MessageBox.Show($"Failed to create save directory: {ex.Message}");
            }
        }

        private void Border_DragEnter(object sender, DragEventArgs e) {
            if (e.Data.GetDataPresent(DataFormats.FileDrop)) {
                e.Effects = DragDropEffects.Copy;
            } else {
                e.Effects = DragDropEffects.None;
            }
        }

        private void Border_Drop(object sender, DragEventArgs e) {
            if (e.Data.GetDataPresent(DataFormats.FileDrop)) {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop);
                ProcessFiles(files);
            }
        }

        private void BrowseButton_Click(object sender, RoutedEventArgs e) {
            var openFileDialog = new OpenFileDialog {
                Multiselect = true,
                Filter = "Image files (*.jpg, *.jpeg)|*.jpg;*.jpeg",
                Title = "Select JPG Images"
            };

            if (openFileDialog.ShowDialog() == true) {
                ProcessFiles(openFileDialog.FileNames);
            }
        }

        private void ProcessFiles(string[] files) {
            _selectedFiles.Clear();

            foreach (string file in files) {
                string extension = Path.GetExtension(file).ToLower();
                if (extension == ".jpg" || extension == ".jpeg") {
                    try {
                        var imageFile = new ImageFile {
                            FilePath = file,
                            FileName = Path.GetFileName(file),
                            Thumbnail = new BitmapImage(new Uri(file))
                        };
                        _selectedFiles.Add(imageFile);
                    }
                    catch (Exception ex) {
                        MessageBox.Show($"Error loading file {file}: {ex.Message}");
                    }
                }
            }

            if (_selectedFiles.Count > 0) {
                FilesListView.ItemsSource = _selectedFiles;
                FilesListView.Visibility = Visibility.Visible;
            } else {
                MessageBox.Show("No valid JPG files were selected.");
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e) {
            if (_selectedFiles.Count < 3) {
                MessageBox.Show("Please select at least 3 JPG files to save.");
                return;
            }

            try {
                int fileNumber = 1;
                int savedCount = 0;

                foreach (var file in _selectedFiles) {
                    string newFileName = $"image-{fileNumber}.jpg";
                    string destinationPath = Path.Combine(_saveDirectory, newFileName);

                    // Ensure we don't overwrite existing files
                    while (File.Exists(destinationPath)) {
                        fileNumber++;
                        newFileName = $"image-{fileNumber}.jpg";
                        destinationPath = Path.Combine(_saveDirectory, newFileName);
                    }

                    File.Copy(file.FilePath, destinationPath);
                    savedCount++;
                    fileNumber++;
                }

                MessageBox.Show($"Successfully saved {savedCount} files");
                _selectedFiles.Clear();
                FilesListView.ItemsSource = null;
                FilesListView.Visibility = Visibility.Collapsed;
            }
            catch (Exception ex) {
                MessageBox.Show($"Error saving files: {ex.Message}");
            }
        }
    }

    public class ImageFile
    {
        public string FilePath { get; set; }
        public string FileName { get; set; }
        public BitmapImage Thumbnail { get; set; }
    }
}