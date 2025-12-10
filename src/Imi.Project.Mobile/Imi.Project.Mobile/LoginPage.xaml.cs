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
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private async void btnRegister_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new RegisterPage());
        }

        private async void btnLogin_Clicked(object sender, EventArgs e)
        {
            if (txtName.Text == null || txtPassword.Text == null) {
                txtName.Text = "";
                txtPassword.Text = "";
            }
            if (txtName.Text.ToUpper() == "MDE" && txtPassword.Text.ToUpper() == "MDE")
            {
                await Navigation.PushAsync(new MyBooksPage());
            }
            else {
                txtPassword.Text = "";
                lblMessage.Text = "Incorrect login";
                await DisplayAlert("Login incorrect", "The password or login name is incorrect", "OK");
            }
        }
    }
}