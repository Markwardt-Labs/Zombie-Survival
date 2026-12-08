namespace Markwardt.ZombieSurvival;

/// <summary>Runs background painting on the thread pool and can stop it: once <see cref="Stop"/> is called no queued job starts, a running job that calls <see cref="Check"/> ends early, and the call returns when every job that was running has ended. The game stops its pool when the tree exits so no worker is still creating images while the engine shuts down.</summary>
public sealed class WorkerPool
{
    private readonly CancellationTokenSource cancel = new();

    private readonly ConcurrentDictionary<Task, bool> running = [];

    /// <summary>Gets the pool the art painters use, stopped by <see cref="Boot"/> when the game exits.</summary>
    public static WorkerPool Art { get; } = new();

    /// <summary>Gets whether <see cref="Stop"/> was called.</summary>
    public bool Stopping => cancel.IsCancellationRequested;

    /// <summary>Gets how many jobs are queued or running.</summary>
    public int Active => running.Count;

    /// <summary>Starts a job. Once the pool is stopping the returned task is canceled and the job never runs.</summary>
    public Task<T> Run<T>(Func<T> work)
    {
        if (Stopping)
        {
            return Task.FromCanceled<T>(cancel.Token);
        }

        Task<T> task = Task.Run(work, cancel.Token);
        Track(task);
        return task;
    }

    /// <summary>Starts a job with no result; see <see cref="Run{T}"/>.</summary>
    public Task Run(Action work)
    {
        if (Stopping)
        {
            return Task.FromCanceled(cancel.Token);
        }

        Task task = Task.Run(work, cancel.Token);
        Track(task);
        return task;
    }

    /// <summary>Called by long painters between pieces of work: throws when the pool is stopping, which ends the job as canceled.</summary>
    public void Check()
        => cancel.Token.ThrowIfCancellationRequested();

    /// <summary>Returns the result of a job, or null when it was canceled or failed because the pool stopped, so a caller can paint on the spot instead.</summary>
    public static T? Taken<T>(Task<T>? job)
        where T : class
    {
        if (job == null)
        {
            return null;
        }

        try
        {
            return job.GetAwaiter().GetResult();
        }
        catch (OperationCanceledException)
        {
            return null;
        }
    }

    /// <summary>Stops the pool and waits up to <paramref name="milliseconds"/> for the jobs that were running; returns whether all of them ended.</summary>
    public bool Stop(int milliseconds = 5000)
    {
        cancel.Cancel();
        Task[] pending = [.. running.Keys];
        try
        {
            return Task.WaitAll(pending, milliseconds);
        }
        catch (AggregateException)
        {
            return true;
        }
    }

    private void Track(Task task)
    {
        running[task] = true;
        task.ContinueWith(t => running.TryRemove(t, out _), TaskScheduler.Default);
    }
}
