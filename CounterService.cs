namespace BlazorInWinforms;

public class CounterService : ICounterService
{
    public int IncrementCounter(int value) => value + 1;

    public void OpenWindowsDialog(int counter)
    {
       MessageBox.Show($"Current counter value is {counter}.","From Blazor");
    }
}
