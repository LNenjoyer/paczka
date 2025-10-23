
namespace paczka
{
    public partial class MainPage : ContentPage
    {


        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
            
            if (rad1.IsChecked == true)
            {
                img.Source = "pocztowka.png";
                cen.Text = "Cena: 1zł";
            }
            else if (rad2.IsChecked == true)
            {
                img.Source = "list.png";
                cen.Text = "Cena: 1,5 zł";
            }
            else if (rad3.IsChecked == true)
            {
                img.Source = "paczka.png";
                cen.Text = "Cena: 10 zł";
            }
        }
        private void OnCounterClicked1(object? sender, EventArgs e)
        {
            string kpoczt = kod.Text;
            if(int.TryParse(kpoczt,out int result)){
                if (kpoczt.Length == 5)
                {
                    wiadom.Text = "Dane przesyłki zostały wprowadone";
                }
                else
                {
                    wiadom.Text = "Nieprwidłowa liczba cyfr w kodzie pocztowym";

                }
            }
            else
            {
                wiadom.Text = "Kod pocztowy powinien się składać z samych cyfr";

            }

        }
    }
}
