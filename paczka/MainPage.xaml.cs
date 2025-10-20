namespace paczka
{
    public partial class MainPage : ContentPage
    {
        //int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCounterClicked(object? sender, EventArgs e)
        {
            //count++;

            //if (count == 1)
            //    CounterBtn.Text = $"Clicked {count} time";
            //else
            //    CounterBtn.Text = $"Clicked {count} times";

            //SemanticScreenReader.Announce(CounterBtn.Text);
        }


        //<VerticalStackLayout
        //    Padding = "30,0"
        //    Spacing="25">

        //    <Grid>
                
        //    </Grid>
            
            
            
            
        //    <Image
        //        Source = "dotnet_bot.png"
        //        HeightRequest="185"
        //        Aspect="AspectFit"
        //        SemanticProperties.Description="dot net bot in a hovercraft number nine" />

        //    <Label
        //        Text = "Hello, World!"
        //        Style="{StaticResource Headline}"
        //        SemanticProperties.HeadingLevel="Level1" />

        //    <Label
        //        Text = "Welcome to &#10;.NET Multi-platform App UI"
        //        Style="{StaticResource SubHeadline}"
        //        SemanticProperties.HeadingLevel="Level2"
        //        SemanticProperties.Description="Welcome to dot net Multi platform App U I" />

        //    <Button
        //        x:Name="CounterBtn"
        //        Text="Click me" 
        //        SemanticProperties.Hint="Counts the number of times you click"
        //        Clicked="OnCounterClicked"
        //        HorizontalOptions="Fill" />
        //</VerticalStackLayout>
    }
}
