namespace Task2
{
	public static class CounterServer
	{
		private static int _count;
		private static readonly ReaderWriterLockSlim _lock = new ReaderWriterLockSlim();

		public static int GetCount()
		{
			_lock.EnterReadLock();
			try
			{
				Thread.Sleep(3000);
				return _count;
			}
			finally
			{
				_lock.ExitReadLock();
			}
		}

		public static void AddToCount(int value)
		{
			_lock.EnterWriteLock();
			try
			{
				Thread.Sleep(3000);
				_count += value;
			}
			finally
			{
				_lock.ExitWriteLock();
			}
		}
	}
}
