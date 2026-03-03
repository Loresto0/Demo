using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvaloniaApplication1.Context;
using AvaloniaApplication1.Models;
using MsBox.Avalonia;
using System.Linq;
using System.Text;

namespace AvaloniaApplication1;

public partial class AddAndEditWindow : Window
{
    public ProductWindow _productWindow;
    public AddAndEditWindow()
    {
        InitializeComponent();
    }

    public AddAndEditWindow(ProductWindow productWindow)
    {
        InitializeComponent();
        PullComboBox();

        _productWindow = productWindow;

        ButtonSave.Content = "Добавить данные";
        ButtonSave.Click += ButtonSave_Click;
        DataContext = new Product();
    }


    public AddAndEditWindow(Product product, ProductWindow productWindow)
    {
        InitializeComponent();
        PullComboBox();
        _productWindow = productWindow;

        ButtonSave.Content = "Сохранить данные";
        ButtonSave.Click += ButtonSave_Click1; ;
        DataContext = product;

        DateProdPicker.SelectedDate = product.Dateproduction;

        BoxManufacturer.SelectedItem = product.IdmanufacturerNavigation.Namemanufacturer;
    }


    private async void ButtonSave_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var product = DataContext as Product;
        StringBuilder errors = new StringBuilder();

        if (product.Nameproduct == null)
        {
            errors.AppendLine("Вы не заполнили название");
        }

        if (product.Cost <= 0)
        {
            errors.AppendLine("Вы не заполнили поле цена");
        }

        if (BoxManufacturer.SelectedIndex == -1)
        {
            errors.AppendLine("Вы не выбрали производителя");
        }

        if (DateProdPicker.SelectedDate.HasValue == false)
        {
            errors.AppendLine("Вы не выбрали дату производства");
        }

        if (errors.Length > 0)
        {
            var message = MessageBoxManager.GetMessageBoxStandard("Уведомление",
                      errors.ToString(), MsBox.Avalonia.Enums.ButtonEnum.Ok,
                      MsBox.Avalonia.Enums.Icon.Error);
            await message.ShowAsync();
            return;
        }

        var context = new GalkinContext();

        product.IdmanufacturerNavigation = context.Manufacturers.FirstOrDefault(x => x.Namemanufacturer == BoxManufacturer.SelectedItem!.ToString())!;
        product.Dateproduction = new System.DateTime(DateProdPicker.SelectedDate!.Value.Year, DateProdPicker.SelectedDate.Value.Month, DateProdPicker.SelectedDate.Value.Day);
        context.Products.Add(product);
        context.SaveChanges();

        _productWindow.GetInfo();
        Close();
    }

    private async void ButtonSave_Click1(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var product = DataContext as Product;
        StringBuilder errors = new StringBuilder();

        if(product.Nameproduct == null)
        {
            errors.AppendLine("Вы не заполнили название");
        }

        if (product.Cost <= 0)
        {
            errors.AppendLine("Вы не заполнили поле цена");
        }

        if (BoxManufacturer.SelectedIndex == -1)
        {
            errors.AppendLine("Вы не выбрали производителя");
        }

        if (DateProdPicker.SelectedDate.HasValue == false)
        {
            errors.AppendLine("Вы не выбрали дату производства");
        }

        if(errors.Length > 0)
        {
            var message = MessageBoxManager.GetMessageBoxStandard("Уведомление",
                      errors.ToString(), MsBox.Avalonia.Enums.ButtonEnum.Ok,
                      MsBox.Avalonia.Enums.Icon.Error);
            await message.ShowAsync();
            return;
        }

       
        var context = new GalkinContext();

        product.IdmanufacturerNavigation = context.Manufacturers.FirstOrDefault(x => x.Namemanufacturer == BoxManufacturer.SelectedItem!.ToString())!;
        product.Dateproduction = new System.DateTime(DateProdPicker.SelectedDate!.Value.Year, DateProdPicker.SelectedDate.Value.Month, DateProdPicker.SelectedDate.Value.Day);
        context.Products.Update(product);
        context.SaveChanges();

        _productWindow.GetInfo();
        Close();
    }

    public void PullComboBox()
    {
        var context = new GalkinContext();
      
        BoxManufacturer.ItemsSource = context.Manufacturers.Select(x=>x.Namemanufacturer).ToList();
    }
}