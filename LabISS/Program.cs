// See https://aka.ms/new-console-template for more information

using System.Collections.ObjectModel;
using System.Configuration;
using System.Data.SQLite;
using LabISS;
using LabISS.domain;
using LabISS.repository;
using LabISS.repository.ormDatabase;
using LabISS.service;
using log4net;
using log4net.Config;
using Microsoft.EntityFrameworkCore;
using System;
using Admin = LabISS.domain.Admin;

public class Program
{
    private static readonly ILog Log = LogManager.GetLogger(typeof(Program));

    [STAThread]
    static void Main(string[] args)
    {
        // Configure log4net
        XmlConfigurator.Configure(new FileInfo("log4net.config"));
        Log.Info("Aplicația a pornit!");
        Console.WriteLine("Program started...");

        // Test connection
        if (TestConnection())
            Log.Info("Test connection successful");
        else
            Log.Error("Test connection failed");

        // Obține string-ul de conexiune din Configurație
        string connectionString = ConfigurationManager.ConnectionStrings["Default"]?.ConnectionString;

        if (string.IsNullOrEmpty(connectionString))
        {
            Console.WriteLine("Eroare: String-ul de conexiune nu a fost găsit!");
            return;
        }

        // Deschiderea conexiunii cu baza de date
        using (SQLiteConnection conn = new SQLiteConnection(connectionString))
        {
            try
            {
                conn.Open();
                Console.WriteLine("Conexiune la baza de date reusita!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Eroare la conectare: {ex.Message}");
            }
        }

        // Creare și configurare DbContextOptionsBuilder
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
        optionsBuilder.UseSqlite(@"Data Source=C:\Users\Asus\OneDrive\Desktop\anul II\Semestrul II\ISS\hospital.db;");

        // Creare context
        var context = new AppDbContext(optionsBuilder.Options);

        // Creare repo și service
        var adminRepo = new AdminDBRepository(context);
        var sectionRepo = new SectionDBRepository(context);
        var pharmacyRepo = new PharmacyDBRepository(context);
        var drugRepo = new DrugDBRepository(context);
        var orderRepo = new OrderDBRepository(context);
        var orderItemRepo = new OrderItemDBRepository(context);
        var _service = new Service(adminRepo, sectionRepo, pharmacyRepo, drugRepo, orderRepo, orderItemRepo);
        
        IEnumerable<LabISS.domain.Admin> admins = adminRepo.FindAll();
        foreach (var a in admins)
        {
            Console.WriteLine(a);
        }
        
        Console.WriteLine("aici");
        
        context.Database.EnsureCreated();
        
        // Inițializare aplicație Windows Forms
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new LogIn(_service));
    }

    public static bool TestConnection()
    {
        try
        {
            using (var connection = DBUtils.GetConnection())
            {
                return true;
            }
        }
        catch (Exception ex)
        {
            Log.Error("Test connection failed: " + ex.Message);
            return false;
        }
    }
}
