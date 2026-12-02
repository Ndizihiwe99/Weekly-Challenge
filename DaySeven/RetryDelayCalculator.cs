//                   Retry Delay Calculator


// Today's challenge focuses on **loops, conditional logic, 
// method parameters, validation, and** `TimeSpan`.

//                       Scenario

// An application communicates with an external service. 
// Sometimes a request fails temporarily, so the application 
// retries it after waiting for a certain amount of time.

// To avoid sending too many requests too quickly,
// the application uses *exponential backoff*: each retry waits 
// twice as long as the previous one, up to a maximum delay.

//                      Requirements

// 1. The first attempt must have a delay of 1 second.
// 2. Each subsequent attempt must double the previous delay.
// 3. The maximum delay must be 8 seconds.
// 4. An attempt number must start at `1`. If `attempt` is less than `1`, throw `ArgumentOutOfRangeException`.
// 5. Return the calculated delay as a `TimeSpan`.

public static class RetryDelayCalculator
{
    public static TimeSpan GetDelay(int attempt)
    {
        

        return TimeSpan.Zero;
    }
}