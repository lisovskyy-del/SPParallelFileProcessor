using System;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;

namespace MainProgram;

public class ParallelFileProcessor
{
    private long _totalBytes = 0;
    private int _fileCount = 0;

    private int _pending = 0;
    private ManualResetEvent _doneEvent = new ManualResetEvent(false);

    public void ProcessDirectory(string path)
    {
        var stopwatch = Stopwatch.StartNew();

        var files = Directory.GetFiles(path, "*", SearchOption.AllDirectories);

        _pending = files.Length;

        foreach (var file in files)
        {
            ThreadPool.QueueUserWorkItem(_ => ProcessFile(file));
        }

        _doneEvent.WaitOne();

        double totalMB = _totalBytes / (1024.0 * 1024.0);
        double seconds = stopwatch.Elapsed.TotalSeconds;
        double throughput = totalMB / seconds;

        Console.WriteLine($"Files processed: {_fileCount}");
        Console.WriteLine($"Total size: {totalMB:F2} MB");
        Console.WriteLine($"Time: {seconds:F2} sec");
        Console.WriteLine($"Throughput: {throughput:F2} MB/sec");
    }

    private void ProcessFile(string filePath)
    {
        try
        {
            using (var md5 = MD5.Create())
            using (var stream = File.OpenRead(filePath))
            {
                md5.ComputeHash(stream);

                long size = stream.Length;

                Interlocked.Add(ref _totalBytes, size);
                Interlocked.Increment(ref _fileCount);
            }
        }
        catch
        {
            // skip
        }
        finally
        {
            if (Interlocked.Decrement(ref _pending) == 0)
            {
                _doneEvent.Set();
            }
        }
    }
}
