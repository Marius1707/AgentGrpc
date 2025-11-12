using Common;
using Microsoft.AspNetCore;

namespace Broker;

public abstract class Program
{
    public static void Main(string[] args)
    {
        WebHost.CreateDefaultBuilder(args)
            .UseStartup<Startup>()
            .ConfigureKestrel(options =>
            {
                options.ConfigureHttpsDefaults(httpsOptions =>
                {
                    httpsOptions.ServerCertificate = GetDevelopmentCertificate();
                });
            })
            .UseUrls(EndpointsConstants.BrokerAddress)
            .Build()
            .Run();   
    }
    
    private static System.Security.Cryptography.X509Certificates.X509Certificate2 GetDevelopmentCertificate()
    {
        const string certificateSubject = "localhost";
        
        using var store = new System.Security.Cryptography.X509Certificates.X509Store(
            System.Security.Cryptography.X509Certificates.StoreName.My, 
            System.Security.Cryptography.X509Certificates.StoreLocation.CurrentUser);
        
        store.Open(System.Security.Cryptography.X509Certificates.OpenFlags.ReadOnly);
        
        var certificates = store.Certificates.Find(
            System.Security.Cryptography.X509Certificates.X509FindType.FindBySubjectName,
            certificateSubject,
            false);
        
        return certificates.Count > 0 ? certificates[0] : null;
    }
}