using System.Configuration;
using HospitalNetworking.jsonprotocol;
using HospitalServices;
using LabISS;
using Microsoft.VisualBasic.ApplicationServices;
using Pharmacy = HospitalModel.Pharmacy;

namespace HospitalClient;

public class StartJsonClient
{
    private static int defaultChatPort = 12345;
    private static string defaultServer = "localhost";

    public static void Main()
    {
        Console.WriteLine("In start");

        string serverIP = ConfigurationManager.AppSettings["TransportServer.Host"] ?? defaultServer;
        int serverPort = defaultChatPort;

        try
        {
            serverPort = int.Parse(ConfigurationManager.AppSettings["HospitalServer.Port"]);
        }
        catch (FormatException ex)
        {
            Console.Error.WriteLine("Wrong port number " + ex.Message);
            Console.WriteLine("Using default port: " + defaultChatPort);
        }
        Console.WriteLine("Using server IP " + serverIP);
        Console.WriteLine("Using server port " + serverPort);

        //ITransportServices server = new TransportServicesRpcProxy(serverIP, serverPort);
        IHospitalServices server = new HospitalJsonProxy(serverIP, serverPort);
            
        LogIn loginForm = new LogIn();
        loginForm.SetServer(server);
        
        Admin adminForm = new Admin();
        adminForm.SetServer(server);

        Section sectionForm = new Section();
        sectionForm.SetServer(server);
        
        LabISS.Pharmacy pharmacyForm = new LabISS.Pharmacy();
        pharmacyForm.SetServer(server);

        loginForm.SetMainForm(adminForm, sectionForm, pharmacyForm);

        Application.Run(loginForm);
    }
}