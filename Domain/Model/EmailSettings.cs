namespace Domain.Model
{
    public class EmailSettings
    {
 
            public string From { get; set; }
            public string URL { get; set; }
            public string UserName { get; set; }
            public string Password { get; set; }
            public int Port { get; set; }
            public bool EnableSsl { get; set; }

    }
}
