using System.Diagnostics;

namespace ApKt03;

public static class Logic
{
	public static async Task RunLogic()
	{
		const int toRunCount = 50;
		const int initialCount = 30;
		const string url = "https://cachefly.cachefly.net/1mb.test";

		var httpClient = new HttpClient();

		Console.WriteLine("Running non-async Wait Semaphore Slim:");
		var stopwatch = Stopwatch.StartNew();
		RunSimpleBlockingSemaphoreSlim(httpClient, toRunCount, initialCount, url);
		stopwatch.Stop();
		Console.WriteLine($"Took: {stopwatch.ElapsedMilliseconds:N0}ms");

		Console.Write(Environment.NewLine);

		Console.WriteLine("Running async Wait Semaphore Slim:");
		stopwatch.Restart();
		await RunSemaphoreSlimAsync(httpClient, toRunCount, initialCount, url);
		stopwatch.Stop();
		Console.WriteLine($"Took: {stopwatch.ElapsedMilliseconds:N0}ms");

		Console.Write(Environment.NewLine);

		Console.WriteLine("Running Prioritized Semaphore Slim:");
		await RunPrioritizedSemaphoreSlim();
	}

	private static void RunSimpleBlockingSemaphoreSlim(HttpClient client, int toRun, int initialCount, string url)
	{
		var semaphore = new SemaphoreSlim(initialCount, toRun);

		var tasks = new Task[toRun];
		for (var i = 0; i < tasks.Length; i++)
		{
			var task = Task.Run(async () =>
			{
				// ReSharper disable once MethodHasAsyncOverload
				semaphore.Wait();
				try
				{
					var result = await client.GetByteArrayAsync(url);
					Console.WriteLine($"Completed: {result.Length}");
				}
				finally
				{
					semaphore.Release();
				}
			});

			tasks[i] = task;
		}

		Task.WaitAll(tasks);
	}

	private static async Task RunSemaphoreSlimAsync(HttpClient client, int toRun, int initialCount, string url)
	{
		var semaphore = new SemaphoreSlim(initialCount, toRun);

		var tasks = new Task[toRun];
		for (var i = 0; i < tasks.Length; i++)
		{
			var task = Task.Run(async () =>
			{
				await semaphore.WaitAsync();
				try
				{
					var result = await client.GetByteArrayAsync(url);
					Console.WriteLine($"Completed: {result.Length}");
				}
				finally
				{
					semaphore.Release();
				}
			});

			tasks[i] = task;
		}

		await Task.WhenAll(tasks);
	}

	private static async Task RunPrioritizedSemaphoreSlim()
	{
	}
}
