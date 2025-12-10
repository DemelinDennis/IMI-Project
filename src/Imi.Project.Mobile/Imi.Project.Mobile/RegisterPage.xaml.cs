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
    public partial class RegisterPage : ContentPage
    {
        public RegisterPage()
        {
            InitializeComponent();
        }

        private async void btnCreateAcc_Clicked(object sender, EventArgs e)
        {
            if (txtPassword.Text == txtRepeatPassword.Text && txtName.Text != "")
            {
                await DisplayAlert("Succes!", "Succesfull login create", "OK!");
            }
            else await DisplayAlert("Error", "Try again", "Ok");
        }
    }
}