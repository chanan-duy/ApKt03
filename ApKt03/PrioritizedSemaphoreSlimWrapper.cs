namespace ApKt03;

public class PrioritizedSemaphoreSlimWrapper
{
	private readonly SemaphoreSlim _mainSemaphore;
	private readonly SemaphoreSlim _gateSemaphore = new(1, 1);
	private readonly SemaphoreSlim _stateSemaphore = new(1, 1);
	private int _highWaiters;

	public PrioritizedSemaphoreSlimWrapper(int initialCount, int maxCount)
	{
		_mainSemaphore = new SemaphoreSlim(initialCount, maxCount);
	}

	public async Task RunWithWaitHighAsync(Func<Task> func)
	{
		await _stateSemaphore.WaitAsync();
		try
		{
			_highWaiters += 1;
			if (_highWaiters == 1)
			{
				await _gateSemaphore.WaitAsync();
			}
		}
		finally
		{
			_stateSemaphore.Release();
		}

		await _mainSemaphore.WaitAsync();
		try
		{
			await func();
		}
		finally
		{
			_mainSemaphore.Release();

			await _stateSemaphore.WaitAsync();
			try
			{
				_highWaiters--;
				if (_highWaiters == 0)
				{
					_gateSemaphore.Release();
				}
			}
			finally
			{
				_stateSemaphore.Release();
			}
		}
	}

	public async Task RunWithWaitLowAsync(Func<Task> func)
	{
		await _gateSemaphore.WaitAsync();
		_gateSemaphore.Release();

		await _mainSemaphore.WaitAsync();
		try
		{
			await func();
		}
		finally
		{
			_mainSemaphore.Release();
		}
	}
}
