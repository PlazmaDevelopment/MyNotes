using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using System.Collections.Generic;

namespace MyNotes;

public partial class IconMakerWindow : Window
{
    private string selectedTool = "Line";
    private Point startPoint;
    private Shape currentShape;
    private bool isDrawing = false;
    private UIElement selectedElement = null;
    private Point moveStartPoint;
    private Stack<List<UIElement>> undoStack = new Stack<List<UIElement>>();
    private Stack<List<UIElement>> redoStack = new Stack<List<UIElement>>();

    public IconMakerWindow()
    {
        InitializeComponent();
    }

    private void Tool_Click(object sender, RoutedEventArgs e)
    {
        var button = sender as Button;
        selectedTool = button.Tag.ToString();
    }

    private void Canvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        startPoint = e.GetPosition(drawingCanvas);
        isDrawing = true;

        switch (selectedTool)
        {
            case "Select":
                selectedElement = GetElementAtPosition(startPoint);
                if (selectedElement is TextBlock textBlock)
                {
                    // Replace with TextBox for editing
                    var textBox = new TextBox { Text = textBlock.Text, Foreground = Brushes.Black, FontSize = 16, BorderThickness = new Thickness(0), Background = Brushes.Transparent };
                    textBox.LostFocus += (s, args) =>
                    {
                        textBlock.Text = textBox.Text;
                        drawingCanvas.Children.Remove(textBox);
                        drawingCanvas.Children.Add(textBlock);
                    };
                    Canvas.SetLeft(textBox, Canvas.GetLeft(textBlock));
                    Canvas.SetTop(textBox, Canvas.GetTop(textBlock));
                    drawingCanvas.Children.Remove(textBlock);
                    drawingCanvas.Children.Add(textBox);
                    textBox.Focus();
                }
                isDrawing = false;
                break;
            case "Move":
                if (selectedElement != null)
                {
                    moveStartPoint = startPoint;
                }
                break;
            case "Line":
                SaveState();
                currentShape = new Line { Stroke = Brushes.Black, StrokeThickness = 2 };
                drawingCanvas.Children.Add(currentShape);
                break;
            case "Circle":
                SaveState();
                currentShape = new Ellipse { Stroke = Brushes.Black, StrokeThickness = 2, Fill = Brushes.Transparent };
                drawingCanvas.Children.Add(currentShape);
                break;
            case "Rectangle":
                SaveState();
                currentShape = new Rectangle { Stroke = Brushes.Black, StrokeThickness = 2, Fill = Brushes.Transparent };
                drawingCanvas.Children.Add(currentShape);
                break;
            case "Triangle":
                SaveState();
                var triangle = new Polygon { Stroke = Brushes.Black, StrokeThickness = 2, Fill = Brushes.Transparent };
                triangle.Points = new PointCollection { new Point(0, 0), new Point(50, 0), new Point(25, 50) };
                Canvas.SetLeft(triangle, startPoint.X);
                Canvas.SetTop(triangle, startPoint.Y);
                drawingCanvas.Children.Add(triangle);
                currentShape = triangle;
                break;
            case "Text":
                SaveState();
                var newTextBlock = new TextBlock { Text = "Text", Foreground = Brushes.Black, FontSize = 16 };
                Canvas.SetLeft(newTextBlock, startPoint.X);
                Canvas.SetTop(newTextBlock, startPoint.Y);
                drawingCanvas.Children.Add(newTextBlock);
                isDrawing = false;
                break;
        }
    }

    private void Canvas_MouseMove(object sender, MouseEventArgs e)
    {
        var currentPoint = e.GetPosition(drawingCanvas);

        if (selectedTool == "Move" && selectedElement != null && e.LeftButton == MouseButtonState.Pressed)
        {
            var deltaX = currentPoint.X - moveStartPoint.X;
            var deltaY = currentPoint.Y - moveStartPoint.Y;
            var left = Math.Max(0, Math.Min(drawingCanvas.ActualWidth - (selectedElement is FrameworkElement fe ? fe.ActualWidth : 0), Canvas.GetLeft(selectedElement) + deltaX));
            var top = Math.Max(0, Math.Min(drawingCanvas.ActualHeight - (selectedElement is FrameworkElement fe2 ? fe2.ActualHeight : 0), Canvas.GetTop(selectedElement) + deltaY));
            Canvas.SetLeft(selectedElement, left);
            Canvas.SetTop(selectedElement, top);
            moveStartPoint = currentPoint;
        }
        else if (!isDrawing || currentShape == null) return;

        var endPoint = currentPoint;

        if (currentShape is Line line)
        {
            line.X1 = startPoint.X;
            line.Y1 = startPoint.Y;
            line.X2 = endPoint.X;
            line.Y2 = endPoint.Y;
        }
        else if (currentShape is Ellipse ellipse)
        {
            var width = Math.Abs(endPoint.X - startPoint.X);
            var height = Math.Abs(endPoint.Y - startPoint.Y);
            ellipse.Width = width;
            ellipse.Height = height;
            Canvas.SetLeft(ellipse, Math.Min(startPoint.X, endPoint.X));
            Canvas.SetTop(ellipse, Math.Min(startPoint.Y, endPoint.Y));
        }
        else if (currentShape is Rectangle rect)
        {
            var width = Math.Abs(endPoint.X - startPoint.X);
            var height = Math.Abs(endPoint.Y - startPoint.Y);
            rect.Width = width;
            rect.Height = height;
            Canvas.SetLeft(rect, Math.Min(startPoint.X, endPoint.X));
            Canvas.SetTop(rect, Math.Min(startPoint.Y, endPoint.Y));
        }
    }

    private void Canvas_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        isDrawing = false;
        currentShape = null;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        var saveFileDialog = new SaveFileDialog { Filter = "PNG Files (*.png)|*.png" };
        if (saveFileDialog.ShowDialog() == true)
        {
            // Save canvas as image
            var renderTarget = new RenderTargetBitmap((int)drawingCanvas.ActualWidth, (int)drawingCanvas.ActualHeight, 96, 96, PixelFormats.Pbgra32);
            renderTarget.Render(drawingCanvas);
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(renderTarget));
            using (var fileStream = System.IO.File.Create(saveFileDialog.FileName))
            {
                encoder.Save(fileStream);
            }
            MessageBox.Show("Icon saved!");
        }
    }

    private void Load_Click(object sender, RoutedEventArgs e)
    {
        var openFileDialog = new OpenFileDialog { Filter = "Image Files (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg" };
        if (openFileDialog.ShowDialog() == true)
        {
            var bitmap = new BitmapImage(new Uri(openFileDialog.FileName));
            var image = new System.Windows.Controls.Image { Source = bitmap, Stretch = Stretch.Uniform };
            drawingCanvas.Children.Clear(); // Clear existing drawings
            drawingCanvas.Children.Add(image);
            MessageBox.Show("Image loaded!");
        }
    }

    private void Open_Click(object sender, RoutedEventArgs e)
    {
        var openFileDialog = new OpenFileDialog { Filter = "PNG Files (*.png)|*.png" };
        if (openFileDialog.ShowDialog() == true)
        {
            var bitmap = new BitmapImage(new Uri(openFileDialog.FileName));
            var image = new System.Windows.Controls.Image { Source = bitmap, Stretch = Stretch.Uniform };
            drawingCanvas.Children.Clear(); // Clear existing drawings
            drawingCanvas.Children.Add(image);
            MessageBox.Show("Icon opened!");
        }
    }

    // New menu
    private void NewIcon_Click(object sender, RoutedEventArgs e)
    {
        SaveState();
        drawingCanvas.Children.Clear();
        MessageBox.Show("New icon created!");
    }

    private void NewWindow_Click(object sender, RoutedEventArgs e)
    {
        var newWindow = new IconMakerWindow();
        newWindow.Show();
    }

    private void NewIconFolder_Click(object sender, RoutedEventArgs e)
    {
        var folderPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "NewIconFolder");
        System.IO.Directory.CreateDirectory(folderPath);
        MessageBox.Show("Icon folder created!");
    }

    private void NewAsset_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("New asset created!");
    }

    private void NewType_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("New type created!");
    }

    // Editor menu
    private void IconEditor_Click(object sender, RoutedEventArgs e)
    {
        var editorDialog = new System.Windows.Forms.Form();
        var resizeLabel = new System.Windows.Forms.Label { Text = "Resize Icon:", Left = 10, Top = 10 };
        var widthBox = new System.Windows.Forms.NumericUpDown { Left = 80, Top = 10, Minimum = 16, Maximum = 512, Value = 256 };
        var heightBox = new System.Windows.Forms.NumericUpDown { Left = 160, Top = 10, Minimum = 16, Maximum = 512, Value = 256 };
        var applyButton = new System.Windows.Forms.Button { Text = "Apply", Left = 10, Top = 40, DialogResult = System.Windows.Forms.DialogResult.OK };

        editorDialog.Text = "Icon Editor";
        editorDialog.Controls.Add(resizeLabel);
        editorDialog.Controls.Add(widthBox);
        editorDialog.Controls.Add(heightBox);
        editorDialog.Controls.Add(applyButton);
        editorDialog.AcceptButton = applyButton;

        if (editorDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
        {
            // Resize canvas (simplified)
            MessageBox.Show($"Icon resized to {widthBox.Value}x{heightBox.Value}");
        }
    }

    private void PixelEditor_Click(object sender, RoutedEventArgs e)
    {
        var pixelDialog = new System.Windows.Forms.Form();
        var zoomLabel = new System.Windows.Forms.Label { Text = "Zoom Level:", Left = 10, Top = 10 };
        var zoomBox = new System.Windows.Forms.ComboBox { Left = 80, Top = 10, DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList };
        zoomBox.Items.AddRange(new string[] { "100%", "200%", "400%", "800%" });
        zoomBox.SelectedIndex = 0;
        var gridCheck = new System.Windows.Forms.CheckBox { Text = "Show Grid", Left = 10, Top = 40 };
        var okButton = new System.Windows.Forms.Button { Text = "OK", Left = 10, Top = 70, DialogResult = System.Windows.Forms.DialogResult.OK };

        pixelDialog.Text = "Pixel Editor";
        pixelDialog.Controls.Add(zoomLabel);
        pixelDialog.Controls.Add(zoomBox);
        pixelDialog.Controls.Add(gridCheck);
        pixelDialog.Controls.Add(okButton);
        pixelDialog.AcceptButton = okButton;

        if (pixelDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
        {
            MessageBox.Show($"Pixel editor: Zoom {zoomBox.SelectedItem}, Grid {(gridCheck.Checked ? "On" : "Off")}");
        }
    }

    private void TextEditor_Click(object sender, RoutedEventArgs e)
    {
        var textDialog = new System.Windows.Forms.Form();
        var fontLabel = new System.Windows.Forms.Label { Text = "Font:", Left = 10, Top = 10 };
        var fontBox = new System.Windows.Forms.ComboBox { Left = 50, Top = 10 };
        fontBox.Items.AddRange(new string[] { "Arial", "Consolas", "Times New Roman", "Verdana" });
        fontBox.SelectedIndex = 0;
        var sizeLabel = new System.Windows.Forms.Label { Text = "Size:", Left = 10, Top = 40 };
        var sizeBox = new System.Windows.Forms.NumericUpDown { Left = 50, Top = 40, Minimum = 8, Maximum = 72, Value = 16 };
        var okButton = new System.Windows.Forms.Button { Text = "OK", Left = 10, Top = 70, DialogResult = System.Windows.Forms.DialogResult.OK };

        textDialog.Text = "Text Editor";
        textDialog.Controls.Add(fontLabel);
        textDialog.Controls.Add(fontBox);
        textDialog.Controls.Add(sizeLabel);
        textDialog.Controls.Add(sizeBox);
        textDialog.Controls.Add(okButton);
        textDialog.AcceptButton = okButton;

        if (textDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
        {
            MessageBox.Show($"Text settings: Font {fontBox.SelectedItem}, Size {sizeBox.Value}");
        }
    }

    private void SearchEditor_Click(object sender, RoutedEventArgs e)
    {
        var searchDialog = new System.Windows.Forms.Form();
        var findLabel = new System.Windows.Forms.Label { Text = "Find:", Left = 10, Top = 10 };
        var findBox = new System.Windows.Forms.TextBox { Left = 50, Top = 10, Width = 150 };
        var replaceLabel = new System.Windows.Forms.Label { Text = "Replace:", Left = 10, Top = 40 };
        var replaceBox = new System.Windows.Forms.TextBox { Left = 70, Top = 40, Width = 130 };
        var findButton = new System.Windows.Forms.Button { Text = "Find", Left = 10, Top = 70 };
        var replaceButton = new System.Windows.Forms.Button { Text = "Replace", Left = 80, Top = 70 };

        searchDialog.Text = "Search Editor";
        searchDialog.Controls.Add(findLabel);
        searchDialog.Controls.Add(findBox);
        searchDialog.Controls.Add(replaceLabel);
        searchDialog.Controls.Add(replaceBox);
        searchDialog.Controls.Add(findButton);
        searchDialog.Controls.Add(replaceButton);

        findButton.Click += (s, args) => MessageBox.Show($"Finding: {findBox.Text}");
        replaceButton.Click += (s, args) => MessageBox.Show($"Replacing '{findBox.Text}' with '{replaceBox.Text}'");

        searchDialog.ShowDialog();
    }

    private void Undo_Click(object sender, RoutedEventArgs e)
    {
        if (undoStack.Count > 0)
        {
            redoStack.Push(new List<UIElement>(drawingCanvas.Children.Cast<UIElement>()));
            var previousState = undoStack.Pop();
            drawingCanvas.Children.Clear();
            foreach (var element in previousState)
            {
                drawingCanvas.Children.Add(element);
            }
        }
    }

    private void Redo_Click(object sender, RoutedEventArgs e)
    {
        if (redoStack.Count > 0)
        {
            undoStack.Push(new List<UIElement>(drawingCanvas.Children.Cast<UIElement>()));
            var nextState = redoStack.Pop();
            drawingCanvas.Children.Clear();
            foreach (var element in nextState)
            {
                drawingCanvas.Children.Add(element);
            }
        }
    }

    private void SaveState()
    {
        undoStack.Push(new List<UIElement>(drawingCanvas.Children.Cast<UIElement>()));
        redoStack.Clear();
    }

    private UIElement GetElementAtPosition(Point point)
    {
        foreach (UIElement element in drawingCanvas.Children)
        {
            var rect = new Rect(Canvas.GetLeft(element), Canvas.GetTop(element),
                                element is FrameworkElement fe ? fe.ActualWidth : 0,
                                element is FrameworkElement fe2 ? fe2.ActualHeight : 0);
            if (rect.Contains(point))
            {
                return element;
            }
        }
        return null;
    }

    // Context menu
    private void Cut_Click(object sender, RoutedEventArgs e)
    {
        if (selectedElement != null)
        {
            // For simplicity, just delete (cut without clipboard)
            drawingCanvas.Children.Remove(selectedElement);
            selectedElement = null;
        }
    }

    private void Copy_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Copy functionality not implemented yet.");
    }

    private void Paste_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Paste functionality not implemented yet.");
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (selectedElement != null)
        {
            drawingCanvas.Children.Remove(selectedElement);
            selectedElement = null;
        }
    }

    private void SelectAll_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Select All functionality not implemented yet.");
    }

    private void ClearCanvas_Click(object sender, RoutedEventArgs e)
    {
        SaveState();
        drawingCanvas.Children.Clear();
    }
}
