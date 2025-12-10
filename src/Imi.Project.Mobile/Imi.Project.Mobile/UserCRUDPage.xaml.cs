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
    public partial class UserCRUDPage : ContentPage
    {
        IBookService bookService;
        public UserCRUDPage()
        {
            InitializeComponent();
            bookService = new MockBookService();
        }

        private async void btnAdmin_Clicked(object sender, EventArgs e)
        {

            await Navigation.PushAsync(new AdminCRUDPage());
        }

        private async void btnSave_Clicked(object sender, EventArgs e)
        {
            var newbook = new Book { Titel = txtTitel.Text, ReleaseDate = dateRelease.Date, Id = Guid.NewGuid(), AmountPages = Convert.ToInt32(txtAmountPages.Text) };
            await bookService.AddBook(newbook);
            await DisplayAlert("Saved","Book saved","Ok");
        }
    }
}