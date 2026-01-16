using System.Diagnostics;

namespace ApKt03;

public static class Logic
{
	public static async Task RunLogic()
	{
		var httpClient = new HttpClient();

		Console.WriteLine("Running non-async Wait Semaphore Slim:");
		var stopwatch = Stopwatch.StartNew();
		await RunSemaphoreSlim(httpClient, false);
		stopwatch.Stop();
		Console.WriteLine($"Took: {stopwatch.ElapsedMilliseconds:N0}ms");

		Console.Write(Environment.NewLine);

		Console.WriteLine("Running async Wait Semaphore Slim:");
		stopwatch.Restart();
		await RunSemaphoreSlim(httpClient, true);
		stopwatch.Stop();
		Console.WriteLine($"Took: {stopwatch.ElapsedMilliseconds:N0}ms");

		Console.Write(Environment.NewLine);

		Console.WriteLine("Running Prioritized Semaphore Slim:");
		await RunPrioritizedSemaphoreSlim();
	}

	private static async Task RunSemaphoreSlim(HttpClient client, bool useAsyncWait)
	{
		const int toRunCount = 50;
		const int initialCount = 30;
		const string url = "https://cachefly.cachefly.net/1mb.test";

		var semaphore = new SemaphoreSlim(initialCount, toRunCount);

		var tasks = new Task[toRunCount];
		for (var i = 0; i < tasks.Length; i++)
		{
			var i1 = i;
			var task = Task.Run(async () =>
			{
				if (useAsyncWait)
				{
					await semaphore.WaitAsync();
				}
				else
				{
					// ReSharper disable once MethodHasAsyncOverload
					semaphore.Wait();
				}

				try
				{
					var result = await client.GetByteArrayAsync(url);
					Console.Write($"Completed ({i1}), got: {result.Length} bytes; ");
				}
				finally
				{
					semaphore.Release();
				}
			});

			tasks[i] = task;
		}

		await Task.WhenAll(tasks);

		Console.Write(Environment.NewLine);
	}

	private static async Task RunPrioritizedSemaphoreSlim()
	{
		const int maxCount = 4;
		const int initialCount = 4;

		var semaphore = new PrioritizedSemaphoreSlimWrapper(initialCount, maxCount);

		var tasksHigh = ConstructTasks("high", 2, true);
		var tasksLow = ConstructTasks("low", 3, false);
		var tasksHighAgain = ConstructTasks("highAgain", 4, true);
		var tasksLowAgain = ConstructTasks("lowAgain", 3, false);

		await Task.WhenAll(tasksHigh.Concat(tasksLow).Concat(tasksHighAgain).Concat(tasksLowAgain).ToArray());

		return;

		Task[] ConstructTasks(string name, int count, bool highPriority)
		{
			var tasks = new Task[count];
			for (var i = 0; i < tasks.Length; i++)
			{
				var i1 = i;
				var task = Task.Run(async () =>
				{
					Console.WriteLine($"Running Wait for {name} ({i1}) ; highPriority? {highPriority}");
					Func<Func<Task>, Task> waitFunc = highPriority ? semaphore.RunWithWaitHighAsync : semaphore.RunWithWaitLowAsync;

					await waitFunc(async () =>
					{
						await Task.Delay(TimeSpan.FromSeconds(2));
						Console.WriteLine($"Completed {name} ({i1})");
					});
				});

				tasks[i] = task;
			}

			return tasks;
		}
	}
}
