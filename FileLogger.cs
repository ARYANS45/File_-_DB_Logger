namespace LoggerManager
{
    internal class FileLogger : Logger
    {
        public static string istrErrorLogFilePath;
        public FileLogger(string path)
        {
            istrErrorLogFilePath = path;
        }
        public override void LogInfo(string astrInfo)
        {
           File.AppendAllText(istrErrorLogFilePath, "***** Info :" + DateTime.Now.ToString() + "*****\n");
           File.AppendAllText(istrErrorLogFilePath, astrInfo);
        }
        public override void LogError(string astrError)
        {
            File.AppendAllText(istrErrorLogFilePath, "***** Info :" + DateTime.Now.ToString() + "*****\n");
            File.AppendAllText(istrErrorLogFilePath, astrError);
        }
    }
}
