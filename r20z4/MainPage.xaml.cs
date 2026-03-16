namespace r20z4
{
    public partial class MainPage : ContentPage
    {
        string[] Urls =
        {
            "https://wykop.pl/cdn/c3201142/comment_xCyDepHr3dOkAypqcKfXAIkzAjIGXFih.jpg",
            "https://ocdn.eu/pulscms-transforms/1/eeTk9kpTURBXy82NTY3Nzk5ODI5Y2FjNTZiYzExNTVlMDAyNTdlZTE5ZS5qcGeSlQMAzJLNEkHNCkSTBc0EsM0CpN4AAaEwAQ",
            "https://ocdn.eu/images/pulscms/NzE7MDA_/57a12e55a5e58c37dd4fa06a961ab4f4.jpeg",
            "https://a.pinatafarm.com/1080x608/3f1b7c45bb/wtf-31c832a0a819cc1dfddbf32ec14f806e-meme.jpeg",
            "https://t3.ftcdn.net/jpg/17/06/33/36/360_F_1706333664_dPMjl3IttbP0QPGk1YCcuhs7nRRQV2ur.jpg"
        };

        public MainPage()
        {
            InitializeComponent();

            for(int i = 0; i < Urls.Length; i++)
            {
                var frame = new Frame
                {
                    CornerRadius = 15,
                    WidthRequest = 500,
                    BorderColor = Colors.Green,

                    Content = new Grid
                    {
                        Children =
                        {
                            new Image
                            {
                                Aspect = Aspect.AspectFill,
                                HeightRequest = 200,
                                WidthRequest = 300,
                                Source = new UriImageSource
                                {
                                    Uri = new Uri(Urls[i]),
                                    CacheValidity = new TimeSpan(3, 0, 0, 0)
                                }
                            },

                            new Label
                            {
                                Text = $"zdjecie nr: {i+1}"
                            }
                        }
                    }
                };

                var nr = i+1;
                var tapGesture = new TapGestureRecognizer();
                tapGesture.Tapped += async (s, e) =>
                {
                    await DisplayAlert("Kliknieto", $"zdjiecie {nr}", "ok");
                };

                frame.GestureRecognizers.Add(tapGesture);
                Vertical.Children.Add(frame);
            }
        }
    }
}
