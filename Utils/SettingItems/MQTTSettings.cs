namespace DAL.UnitOfWork
{
    public class MQTTSettings
    {
        public String Host { get; set; }

        public int Port { get; set; }

        public String Username { get; set; }

        public String Password { get; set; }

        public String ClientID { get; set; } = Guid.NewGuid().ToString();

        public int Timeout { get; set; }
        
        public bool UseTls { get; set; } = false;
    }


}
