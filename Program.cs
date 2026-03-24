using Microsoft.Data.SqlClient;
using System;
using System.Collections;
using System.Data;
namespace LoggerManager
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string lstrRoot = "D:\\c#.net\\LoggerManager";
            string logFilePath = Path.Combine(lstrRoot, "LogError.txt");
            Logger lobj = new FileLogger(logFilePath);
            lobj.LogInfo("this is test info logging.");
            lobj.LogError("this is test error logging.");

        }
    }
}  

