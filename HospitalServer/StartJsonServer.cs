using System.Configuration;
using HospitalNetworking.utils;
using HospitalServices;
using LabISS.repository;
using LabISS.repository.ormDatabase;
using Microsoft.EntityFrameworkCore;

namespace HospitalServer;

public class StartJsonServer
{
    private static int defaultPort = 12345;
    private static String defaultId = "127.0.0.1";

    /*[STAThread]*/
    public static void Main(string[] args)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite("Data Source=C:\\Users\\Asus\\OneDrive\\Desktop\\anul II\\Semestrul II\\ISS\\hospital.db") 
            .EnableSensitiveDataLogging()
            .Options;
        var context = new AppDbContext(options);
        IAdminRepo adminRepo = new AdminDBRepository(context);
        ISectionRepo sectionRepo = new SectionDBRepository(context);
        IPharmacyRepo pharmacyRepo = new PharmacyDBRepository(context);
        IOrderRepo orderRepo = new OrderDBRepository(context);
        IDrugRepo drugRepo = new DrugDBRepository(context);
        IOrderItemRepo orderItemRepo = new OrderItemDBRepository(context);
        IHospitalServices transportServerImpl =
            new HospitalServicesImplementation(adminRepo, sectionRepo, pharmacyRepo, orderRepo, drugRepo, orderItemRepo);

        int transportServerPort = defaultPort;
        try
        {
            transportServerPort = int.Parse(ConfigurationManager.AppSettings["HospitalServer.Port"]);
        }
        catch (FormatException nef)
        {
            Console.Error.WriteLine("Wrong Port Number" + nef.Message);
            Console.Error.WriteLine("Using default port " + defaultPort);
        }

        Console.WriteLine("Starting server on port: " + transportServerPort);
        AbstractServer server = new HospitalJsonConcurrentServer(transportServerPort, transportServerImpl);
        try
        {
            server.Start();
        }
        catch (HospitalException e)
        {
            Console.Error.WriteLine("Error starting the server" + e.Message);
        }
        finally
        {
            try
            {
                server.Stop();
            }
            catch (HospitalException e)
            {
                Console.Error.WriteLine("Error stopping server " + e.Message);
            }
        }
    }
}