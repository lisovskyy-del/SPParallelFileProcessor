using System;
using System.Diagnostics;
using System.IO;
using System.Security.Cryptography;
using System.Threading;

namespace MainProgram;

public class Program
{
    public static void Main(string[] args)
    {
        var scanner = new ParallelFileProcessor();
        var sw = System.Diagnostics.Stopwatch.StartNew();

        scanner.ProcessDirectory(@"C:\TestFiles");

        sw.Stop();
    }
}