using QuizzApp.Gui.ViewModels;
using System.Runtime.CompilerServices;

namespace QuizApp.Views;

public partial class MainPage : ContentPage
{
    
    public MainPage()
    {
        InitializeComponent();
       
        BindingContext = new MainViewModel();
    }

}