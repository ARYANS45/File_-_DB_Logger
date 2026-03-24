
using DBconnectivity;
namespace LoggerManager
{
    internal class DBLogger : Logger
    {
        public DBaccessor lobj;
        public DBLogger() 
        {
            string istrcon = "server=localhost\\SQLEXPRESS;Database=student_db;Trusted_Connection=True;TrustServerCertificate=True;";
            lobj = new DBaccessor(istrcon);
        }
        public override void LogInfo(string astrInfo)
        {
            string lstrQuery = $"INSERT INTO ErrorLog (MessageType, Message) VALUES ('INFO', '{astrInfo}')";
            lobj.RunDMLQuery(lstrQuery);
        }
        public override void LogError(string astrError)
        {
            string lstrQuery = $"INSERT INTO ErrorLog (MessageType, Message) VALUES ('ERROR', '{astrError}')";
            lobj.RunDMLQuery(lstrQuery);
        }
    }
}
