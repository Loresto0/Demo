using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using AvaloniaApplication1.Context;
using AvaloniaApplication1.Models;
using Microsoft.EntityFrameworkCore;
using MsBox.Avalonia;
using System.Linq;

namespace AvaloniaApplication1;

public partial class ProductWindow : Window
{
    User _user;
    public ProductWindow()
    {
        InitializeComponent();
    }
    public ProductWindow(User user)
    {
        InitializeComponent();
        _user = user;
        GetInfo();
        PullComboBox();

    }

    public void PullComboBox()
    {
        var context = new GalkinContext();
        var listManufacturer = context.Manufacturers.Select(x => x.Namemanufacturer).ToList();

        listManufacturer.Add("Все");

        FilterBox.ItemsSource = listManufacturer.OrderByDescending(x => x == "Все");
    }

    public void GetInfo()
    {
        var context = new GalkinContext();

        var listProduct = context.Products.Include(x => x.IdmanufacturerNavigation).ToList();

        if (SearchBox.Text != null)
        {
            listProduct = listProduct.Where(x => x.Nameproduct.ToLower().Contains(SearchBox.Text.ToLower())).ToList();
        }

        switch (SortBox.SelectedIndex)
        {
            case 0:
                listProduct = listProduct.OrderBy(x => x.Cost).ToList();
                break;
            case 1:
                listProduct = listProduct.OrderByDescending(x => x.Cost).ToList();
                break;
        }

        if (FilterBox.SelectedIndex != -1 && FilterBox.SelectedIndex != 0)
        {
            listProduct = listProduct.Where(x => x.IdmanufacturerNavigation.Namemanufacturer == FilterBox.SelectedItem!.ToString()).ToList();
        }

        ListProduct.ItemsSource = listProduct;

    }

    private void SearchBox_KeyUp(object? sender, Avalonia.Input.KeyEventArgs e)
    {
        GetInfo();
    }

    private void SortBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        GetInfo();
    }

    private async void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        int idProduct = (int)(sender as Button)!.Tag!;

        var context = new GalkinContext();

        var product = context.Products.Include(x => x.IdmanufacturerNavigation).FirstOrDefault(x => x.Idproduct == idProduct);

        var message = MessageBoxManager.GetMessageBoxStandard("Уведомление",
                      "Вы хотите удалить элемент?", MsBox.Avalonia.Enums.ButtonEnum.YesNo,
                      MsBox.Avalonia.Enums.Icon.Question);
        var result = await message.ShowAsync();

        if (result == MsBox.Avalonia.Enums.ButtonResult.Yes)
        {
            context.Products.Remove(product!);
            context.SaveChanges();

            GetInfo();
        }
    }

    private void ListProduct_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        var product = ListProduct.SelectedItem as Product;

        if (product != null)
        {
            AddAndEditWindow addAndEditWindow = new AddAndEditWindow(product, this);
            addAndEditWindow.Show();
        }
    }

    private void Button_Click_1(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        AddAndEditWindow addAndEditWindow = new AddAndEditWindow(this);
        addAndEditWindow.Show();
    }
}