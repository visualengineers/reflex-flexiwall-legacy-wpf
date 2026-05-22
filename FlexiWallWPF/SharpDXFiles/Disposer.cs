using System;

namespace FlexiWallWPF.SharpDXFiles
{
    public static class Disposer
    {
        public static void SafeDispose<T>(ref T obj)
            where T : class, IDisposable
        {
            if (obj != null)
            {
                obj.Dispose();
                obj = null;
            }
        }
    }
}
