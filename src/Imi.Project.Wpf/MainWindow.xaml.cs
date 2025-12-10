//using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Imi.Project.Wpf.Core.Dtos;
using Imi.Project.Wpf.Core.Dtos.Base;
using System.Text.Json;

namespace Imi.Project.Wpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private HttpClient _httpClient;
        public MainWindow(IHttpClientFactory httpClientFactory)
        {
            InitializeComponent();
            _httpClientFactory = httpClientFactory;
            _httpClient = _httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri("https://localhost:5001/api/Authors");    
        }

        private void lstAuthors_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ClearGrid();
        }
        private void ClearGrid(){
            txtFirstName.Text = "";
            txtName.Text = "";
            txtNationality.Text = "";
            txtSex.Text = "";
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            var response = await _httpClient.GetAsync("");

            if (response.IsSuccessStatusCode)
            {
                var responseStream = await response.Content.ReadAsStreamAsync();
                var authorsResponse = await JsonSerializer.DeserializeAsync<BaseResponseDto<IEnumerable<AuthorResponseDto>>>(responseStream);
                //Remove comments to go further into errors
                //PopulateAuthorsInListBox(authorsResponse.Data);
            }
        }
        private void PopulateAuthorsInListBox(IEnumerable<AuthorResponseDto> authors)
        {
            lstAuthors.Items.Clear();
            foreach (var author in authors)
            {
                lstAuthors.Items.Add(author);
            }
        }
    }
}
