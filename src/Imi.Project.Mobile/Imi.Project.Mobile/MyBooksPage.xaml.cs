using Imi.Project.Mobile.Core.Services;
using Imi.Project.Mobile.Core.Services.Mocking;
using Imi.Project.Mobile.Infrastructure.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace Imi.Project.Mobile
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class MyBooksPage : ContentPage
    {
        IBookService bookService;
        public MyBooksPage()
        {
            InitializeComponent();
            bookService = new MockBookService();
        }
        protected async override void OnAppearing()
        {
            var books = await bookService.GetAllBook();
            List<Book> bookslist = books.ToList();
            List<Grid> gridlist = new List<Grid>();
            for (int i = 0; i < bookslist.Count(); i++)
            {
                Grid ItemGrid = new Grid
                {
                    RowDefinitions =
                    {
                        new RowDefinition { Height = new GridLength(3, GridUnitType.Star) }
                    },
                    ColumnDefinitions =
                    {
                        new ColumnDefinition(),
                        new ColumnDefinition(),
                        new ColumnDefinition()
                    }
                };
                ItemGrid.Children.Add(new Label { Text = bookslist[i].Titel, VerticalOptions = LayoutOptions.CenterAndExpand, HorizontalOptions = LayoutOptions.Start }, 0, i);
                ItemGrid.Children.Add(new Label { Text = bookslist[i].AmountPages.ToString(), VerticalOptions = LayoutOptions.CenterAndExpand, HorizontalOptions = LayoutOptions.Center }, 1, i);
                ItemGrid.Children.Add(new Label { Text = bookslist[i].ReleaseDate.Date.ToString("dd-MM-yyyy"), VerticalOptions = LayoutOptions.CenterAndExpand, HorizontalOptions = LayoutOptions.End }, 2, i);
                gridlist.Add(ItemGrid);
            }
            for (int i = 0; i < gridlist.Count(); i++)
            {
                stackLayout.Children.Add(gridlist[i]);
            }
            base.OnAppearing();
        }

        private async void btnMyAccount_Clicked(object sender, EventArgs e)
        {

            await Navigation.PushAsync(new MyAccountPage());
        }

        private async void btnAddBook_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new UserCRUDPage());
        }
    }
}