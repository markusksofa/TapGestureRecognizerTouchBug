namespace TapGestureRecognizerTouchBug;

public partial class MainPage : ContentPage
{
    int count = 0;

    public MainPage()
    {
        InitializeComponent();
        
#if ANDROID
        Loaded += (_, _) =>
        {
            if (Label.Handler?.PlatformView is Android.Views.View labelAndroid)
            {
                DisplayAlert("Label", "Initialized", "Ok");
                labelAndroid.Touch += (_, e) => e.Handled = false;
            }
        };
#endif
    }

    private void OnCounterClicked(object? sender, EventArgs e)
    {
        count++;

        if (count == 1)
            CounterBtn.Text = $"Clicked {count} time";
        else
            CounterBtn.Text = $"Clicked {count} times";

        SemanticScreenReader.Announce(CounterBtn.Text);
    }
}