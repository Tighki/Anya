using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using ProjectManagementSystem.Models;
using ProjectManagementSystem.Services;

namespace ProjectManagementSystem.Views
{
    public partial class CaptchaView : Window
    {
        private readonly User _user;
        private readonly UserService _userService;
        private List<Image> _puzzlePieces = new();
        private List<int> _correctOrder = new();
        private List<int> _currentOrder = new();

        public CaptchaView(User user)
        {
            InitializeComponent();
            _user = user;
            _userService = new UserService();
            
            // Обновляем данные пользователя из БД для актуального состояния счетчика
            var updatedUser = _userService.GetAllUsers().FirstOrDefault(u => u.Id == _user.Id);
            if (updatedUser != null)
            {
                _user.FailedAttempts = updatedUser.FailedAttempts;
                _user.RoleId = updatedUser.RoleId;
            }
            
            // Убеждаемся, что окно правильно отображается
            Loaded += (s, e) =>
            {
                WindowStartupLocation = WindowStartupLocation.CenterScreen;
            };
            
            InitializePuzzle();
        }

        private void InitializePuzzle()
        {
            var random = new Random();
            var baseDir = AppDomain.CurrentDomain.BaseDirectory;
            var imagePath = System.IO.Path.Combine(baseDir, "crock.jpg");
            
            // Если файл не найден в папке вывода, ищем в корне проекта
            if (!System.IO.File.Exists(imagePath))
            {
                var currentDir = System.IO.Directory.GetCurrentDirectory();
                var possiblePaths = new[]
                {
                    System.IO.Path.Combine(currentDir, "crock.jpg"),
                    System.IO.Path.Combine(baseDir, "..", "..", "..", "crock.jpg"),
                    System.IO.Path.Combine(baseDir, "..", "..", "..", "..", "crock.jpg")
                };
                
                foreach (var path in possiblePaths)
                {
                    if (System.IO.File.Exists(path))
                    {
                        imagePath = System.IO.Path.GetFullPath(path);
                        break;
                    }
                }
            }

            if (!System.IO.File.Exists(imagePath))
            {
                MessageBox.Show("Изображение для капчи не найдено. Убедитесь, что файл crock.jpg находится в папке с приложением.", 
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                DialogResult = false;
                Close();
                return;
            }

            var bitmap = new BitmapImage();
            bitmap.BeginInit();
            bitmap.UriSource = new Uri(imagePath, UriKind.Absolute);
            bitmap.CacheOption = BitmapCacheOption.OnLoad;
            bitmap.EndInit();
            bitmap.Freeze();

            _puzzlePieces.Clear();
            _correctOrder = new List<int> { 0, 1, 2, 3 };
            _currentOrder = new List<int>();
            var shuffled = _correctOrder.OrderBy(x => random.Next()).ToList();

            PuzzleGrid.Children.Clear();
            for (int i = 0; i < 4; i++)
            {
                var piece = new Image
                {
                    Source = CreatePuzzlePiece(bitmap, shuffled[i]),
                    Stretch = Stretch.Fill,
                    Tag = shuffled[i],
                    Cursor = Cursors.Hand,
                    Margin = new Thickness(2)
                };
                piece.MouseLeftButtonDown += Piece_MouseLeftButtonDown;
                piece.Drop += Piece_Drop;
                piece.DragOver += Piece_DragOver;
                piece.AllowDrop = true;
                _puzzlePieces.Add(piece);
                PuzzleGrid.Children.Add(piece);
            }
            
            UpdateCurrentOrder();
            NextButton.IsEnabled = false;
            CheckButton.IsEnabled = true;
        }


        private BitmapSource CreatePuzzlePiece(BitmapSource source, int index)
        {
            int pieceWidth = source.PixelWidth / 2;
            int pieceHeight = source.PixelHeight / 2;
            int x = (index % 2) * pieceWidth;
            int y = (index / 2) * pieceHeight;

            var cropped = new CroppedBitmap(source, new Int32Rect(x, y, pieceWidth, pieceHeight));
            cropped.Freeze();
            return cropped;
        }

        private Image? _draggedPiece;

        private void Piece_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is Image piece)
            {
                _draggedPiece = piece;
                DragDrop.DoDragDrop(piece, piece, DragDropEffects.Move);
            }
        }

        private void Piece_DragOver(object sender, DragEventArgs e)
        {
            if (e.Data.GetData(typeof(Image)) != null)
            {
                e.Effects = DragDropEffects.Move;
            }
            else
            {
                e.Effects = DragDropEffects.None;
            }
            e.Handled = true;
        }

        private void Piece_Drop(object sender, DragEventArgs e)
        {
            if (sender is Image target && e.Data.GetData(typeof(Image)) is Image sourcePiece && sourcePiece != target)
            {
                var tempTag = target.Tag;
                var tempSource = target.Source;

                target.Tag = sourcePiece.Tag;
                target.Source = sourcePiece.Source;

                sourcePiece.Tag = tempTag;
                sourcePiece.Source = tempSource;

                UpdateCurrentOrder();
            }
        }

        private void UpdateCurrentOrder()
        {
            _currentOrder.Clear();
            foreach (Image piece in PuzzleGrid.Children)
            {
                if (piece.Tag is int index)
                {
                    _currentOrder.Add(index);
                }
            }
        }


        private void CheckButton_Click(object sender, RoutedEventArgs e)
        {
            UpdateCurrentOrder();
            if (_currentOrder.SequenceEqual(_correctOrder))
            {
                NextButton.IsEnabled = true;
                MessageBox.Show("Пазл собран правильно! Нажмите 'Далее' для продолжения.", 
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                _userService.IncrementFailedAttempts(_user.Id);
                
                // Обновляем данные пользователя из БД
                var updatedUser = _userService.GetAllUsers().FirstOrDefault(u => u.Id == _user.Id);
                if (updatedUser != null)
                {
                    _user.FailedAttempts = updatedUser.FailedAttempts;
                    _user.RoleId = updatedUser.RoleId;
                }
                
                if (_user.FailedAttempts >= 3 || _user.Role?.Name == "blocked")
                {
                    MessageBox.Show("Пазл собран неверно 3 раза. Учетная запись заблокирована.", 
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    DialogResult = false;
                    Close();
                }
                else
                {
                    MessageBox.Show($"Пазл собран неверно. Попытка {_user.FailedAttempts} из 3. Попробуйте еще раз.", 
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    InitializePuzzle();
                }
            }
        }

        private void NextButton_Click(object sender, RoutedEventArgs e)
        {
            UpdateCurrentOrder();
            if (_currentOrder.SequenceEqual(_correctOrder))
            {
                DialogResult = true;
                Close();
            }
            else
            {
                _userService.IncrementFailedAttempts(_user.Id);
                
                // Обновляем данные пользователя из БД
                var updatedUser = _userService.GetAllUsers().FirstOrDefault(u => u.Id == _user.Id);
                if (updatedUser != null)
                {
                    _user.FailedAttempts = updatedUser.FailedAttempts;
                    _user.RoleId = updatedUser.RoleId;
                }
                
                if (_user.FailedAttempts >= 3 || _user.Role?.Name == "blocked")
                {
                    MessageBox.Show("Пазл собран неверно 3 раза. Учетная запись заблокирована.", 
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    DialogResult = false;
                    Close();
                }
                else
                {
                    MessageBox.Show($"Пазл собран неверно. Попытка {_user.FailedAttempts} из 3. Проверьте правильность сборки.", 
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }
    }
}

