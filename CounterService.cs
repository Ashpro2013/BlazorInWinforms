namespace BlazorInWinforms;

public class CounterService : ICounterService
{
    public int IncrementCounter(int value) => value + 1;
}
