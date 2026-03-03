using Avalonia.Controls;
using AvaloniaApplication1.Context;
using Microsoft.EntityFrameworkCore;
using MsBox.Avalonia;
using System.Linq;

namespace AvaloniaApplication1
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private async void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            GalkinContext context = new GalkinContext();

            if(LoginBox.Text != null && PasswordBox.Text != null)
            {
                var user = context.Users.Include(x => x.IdroleNavigation)
                    .FirstOrDefault(x => x.Login == LoginBox.Text && x.Password == PasswordBox.Text);

                if (user != null) 
                {
                    ProductWindow productWindow = new ProductWindow(user);
                    productWindow.Show();
                    this.Close();
                }
                else
                {
                    var message = MessageBoxManager.GetMessageBoxStandard("Уведомление", 
                        "Не верный логин или пароль", MsBox.Avalonia.Enums.ButtonEnum.Ok, 
                        MsBox.Avalonia.Enums.Icon.Error);
                    await message.ShowAsync();
                }
            }
        }
    }
}