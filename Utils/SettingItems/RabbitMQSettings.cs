namespace DAL.UnitOfWork
{
    public class RabbitMQSettings
    {
     //  List<RabbitMQServer> RabbitMQServers = new List<RabbitMQServer>();
     
     
         public String Host { get; set; }

         public int Port { get; set; }


       //  public String QueueName { get; set; }
         
         public String ExchangeName { get; set; }

       public string UserName { get; set; } = "";
       public string Password { get; set; } = "";

       // Virtual Host (Standard: "/")
       public string VirtualHost { get; set; } = "/";

       // Optional: Automatische Wiederherstellung aktivieren
       public bool AutomaticRecoveryEnabled { get; set; } = true;

       // Optional: Wiederherstellungsintervall in Sekunden
       public int NetworkRecoveryInterval { get; set; } = 10;
    }
    


}
