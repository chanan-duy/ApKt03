namespace ApKt03;

public class PrioritizedSemaphoreSlimWrapper
{
	private readonly SemaphoreSlim _mainSemaphore;
	private readonly SemaphoreSlim _gateSemaphore = new(1, 1);
	private int _highWaiters;

	public PrioritizedSemaphoreSlimWrapper(int initialCount, int maxCount)
	{
		_mainSemaphore = new SemaphoreSlim(initialCount, maxCount);
	}

	public async Task RunWithWaitHighAsync(Func<Task> func)
	{
		if (Interlocked.Increment(ref _highWaiters) == 1)
		{
			await _gateSemaphore.WaitAsync().ConfigureAwait(false);
		}

		await _mainSemaphore.WaitAsync().ConfigureAwait(false);
		try
		{
			await func();
		}
		finally
		{
			_mainSemaphore.Release();

			if (Interlocked.Decrement(ref _highWaiters) == 0)
			{
				_gateSemaphore.Release();
			}
		}
	}

	public async Task RunWithWaitLowAsync(Func<Task> func)
	{
		await _gateSemaphore.WaitAsync().ConfigureAwait(false);
		try
		{
			await _mainSemaphore.WaitAsync().ConfigureAwait(false);
		}
		finally
		{
			_gateSemaphore.Release();
		}

		try
		{
			await func().ConfigureAwait(false);
		}
		finally
		{
			_mainSemaphore.Release();
		}
	}
}
