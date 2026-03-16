namespace r20z2
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();

            var image = new Image
            {
                Source = ImageSource.FromFile("dotnet_bot.png"),
                HeightRequest = 200,
                Aspect = Aspect.AspectFit,
                HorizontalOptions = LayoutOptions.Center
            };
            Vertical.Children.Add(image);

            Image Image = new Image
            {
                HeightRequest = 200,
                Source = new UriImageSource
                {
                    Uri = new Uri("https://wykop.pl/cdn/c3201142/comment_xCyDepHr3dOkAypqcKfXAIkzAjIGXFih.jpg"),
                    CacheValidity = new TimeSpan(7, 0, 0, 0)
                }
            };
            Vertical.Children.Add(Image);

            if (UrlImg.IsLoading)
            {
                IsUrlImgLoaded.Text = "Zdjecie sie laduje";
            }
            else IsUrlImgLoaded.Text = "zdjecie sie zaladowalo";
        }

        private void ImageButton_Clicked(object sender, EventArgs e)
        {
            if (MainImg.Aspect == Aspect.AspectFit) { MainImg.Aspect = Aspect.AspectFill; MainAspect.Text = "Aktualny stan: AspectFill"; }
            else if (MainImg.Aspect == Aspect.AspectFill) { MainImg.Aspect = Aspect.Fill; MainAspect.Text = "Aktualny stan: Fill"; }
            else if (MainImg.Aspect == Aspect.Fill) { MainImg.Aspect = Aspect.AspectFit; MainAspect.Text = "Aktualny stan: AspectFit"; }  
        }
    }
}

/*
*********************************
nazwa funkcji: ImageButton_Clicked
opis funkcji: funkcja odpowiada za zmiane wyswietlania zdjecia w zaleznosci od aktualnego stanu i kolejnych klikniec
parametry: object sender, EventArgs e
zwracany typ i opis: brak
autor: Karol Słotwiński
**********************************
*/
