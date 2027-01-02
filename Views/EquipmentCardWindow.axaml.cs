using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Interactivity;
using Avalonia.Media;
using FactoryDesktop.Models;
using FactoryDesktop.Services;
using FactoryDesktop.ViewModels;

namespace FactoryDesktop.Views;

public partial class EquipmentCardWindow : Window
{
    private readonly EquipmentCardViewModel _vm;
    private readonly string _equipmentNumber;

    public EquipmentCardWindow(ApiClient api, Equipment eq, bool openScheduleTab = false)
    {
        InitializeComponent();
        _vm = new EquipmentCardViewModel(api, eq, openScheduleTab);
        _equipmentNumber = eq.EquipmentNumber;
        DataContext = _vm;
        Opened += async (_, _) => await _vm.LoadAsync();
    }

    private async void OnCreateOrderClick(object? sender, RoutedEventArgs e)
    {
        var dlg = new Window
        {
            Title = "Создать заявку",
            Width = 420,
            Height = 480,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            CanResize = false,
            Content = new ScrollViewer
            {
                Content = new StackPanel
                {
                    Margin = new Avalonia.Thickness(16),
                    Spacing = 8,
                    Children =
                    {
                        new TextBlock { Text = "Оборудование" },
                        new TextBox
                        {
                            Text = _equipmentNumber,
                            IsEnabled = false
                        },
                        new TextBlock { Text = "Тип" },
                        new ComboBox
                        {
                            ItemsSource = new[] { "плановая", "аварийная", "текущая" },
                            SelectedIndex = 0
                        },
                        new TextBlock { Text = "Приоритет" },
                        new ComboBox
                        {
                            ItemsSource = new[] { "низкий", "средний", "высокий", "критический" },
                            SelectedIndex = 1
                        },
                        new TextBlock { Text = "Описание" },
                        new TextBox
                        {
                            AcceptsReturn = true,
                            Height = 80,
                            TextWrapping = TextWrapping.Wrap
                        },
                        new TextBlock { Text = "Причина" },
                        new TextBox
                        {
                            AcceptsReturn = true,
                            Height = 60,
                            TextWrapping = TextWrapping.Wrap
                        },
                        new TextBlock { Text = "Плановая дата начала" },
                        new DatePicker(),
                        new TextBlock { Text = "Плановая дата окончания" },
                        new DatePicker()
                    }
                }
            }
        };

        // кнопки "Создать"/"Отмена" внизу окна
        var buttons = new StackPanel
        {
            Orientation = Orientation.Horizontal,
            HorizontalAlignment = HorizontalAlignment.Right,
            Spacing = 8,
            Margin = new Avalonia.Thickness(0, 12, 0, 0)
        };

        var cancelBtn = new Button { Content = "Отмена" };
        cancelBtn.Click += (_, _) => dlg.Close();

        var createBtn = new Button { Content = "Создать" };
        createBtn.Click += (_, _) =>
        {
            // TODO: POST /workorder на сервере отсутствует — показываем заглушку
            dlg.Close();
        };

        buttons.Children.Add(cancelBtn);
        buttons.Children.Add(createBtn);

        if (dlg.Content is ScrollViewer sv && sv.Content is StackPanel sp)
            sp.Children.Add(buttons);

        await dlg.ShowDialog(this);
    }

    private void OnCloseClick(object? sender, RoutedEventArgs e) => Close();
}