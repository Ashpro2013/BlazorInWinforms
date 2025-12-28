namespace BlazorInWinforms;

public interface ICounterService
{
    int IncrementCounter(int counter);
    void OpenWindowsDialog(int counter);
}
