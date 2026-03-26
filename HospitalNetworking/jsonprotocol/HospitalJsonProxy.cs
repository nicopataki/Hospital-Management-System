using System.Collections.Concurrent;
using System.Net.Sockets;
using System.Text.Json;
using System.Text.Json.Serialization;
using HospitalModel;
using HospitalNetworking.dto;
using HospitalServices;
using Newtonsoft.Json;

namespace HospitalNetworking.jsonprotocol;

public class HospitalJsonProxy : IHospitalServices
{
    private string host;
    private int port;

    private IHospitalObserver client;

    private StreamReader input;
    private StreamWriter output;
    private JsonSerializerOptions options;
    private Socket connection;

    private BlockingCollection<Response> qresponses;
    private volatile bool finished;

    public HospitalJsonProxy(string host, int port)
    {
        this.host = host;
        this.port = port;
        options = new JsonSerializerOptions
        {
            Converters = { new JsonStringEnumConverter() }
        };
        qresponses = new BlockingCollection<Response>();
    }

    public HospitalModel.Admin LoginAdmin(HospitalModel.Admin admin, IHospitalObserver client)
    {
        InitializeConnection();

        Request req = JsonProtocolUtils.CreateAdminLoginRequest(admin);
        SendRequest(req);
        Response response = ReadResponse();
        if (response.Type == ResponseType.OK)
        {
            this.client = client;
            return admin;
        }

        if (response.Type == ResponseType.ERROR)
        {
            string err = response.ErrorMessage;
            CloseConnection();
            throw new HospitalException(err);
        }

        return DTOUtils.getAdminDTO(response.Admin);
    }
    
    public HospitalModel.Section LoginSection(HospitalModel.Section section, IHospitalObserver client)
    {
        InitializeConnection();

        Request req = JsonProtocolUtils.CreateSectionLoginRequest(section);
        SendRequest(req);
        Response response = ReadResponse();
        if (response.Type == ResponseType.OK)
        {
            this.client = client;
            return DTOUtils.getSectionDTO(response.Section);
        }

        if (response.Type == ResponseType.ERROR)
        {
            string err = response.ErrorMessage;
            CloseConnection();
            throw new HospitalException(err);
        }

        return DTOUtils.getSectionDTO(response.Section);
    }
    
    public HospitalModel.Pharmacy LoginPharmacy(HospitalModel.Pharmacy pharmacy, IHospitalObserver client)
    {
        InitializeConnection();

        Request req = JsonProtocolUtils.CreatePharmacyLoginRequest(pharmacy);
        SendRequest(req);
        Response response = ReadResponse();
        if (response.Type == ResponseType.OK)
        {
            this.client = client;
            return pharmacy;
        }

        if (response.Type == ResponseType.ERROR)
        {
            string err = response.ErrorMessage;
            CloseConnection();
            throw new HospitalException(err);
        }

        return DTOUtils.getPharmacyDTO(response.Pharmacy);
    }

    public HospitalModel.Admin SearchAdminByName(string name, string password)
    {
        Request req = JsonProtocolUtils.CreateSearchAdminByNameRequest(name, password);
        SendRequest(req);
        Response response = ReadResponse();
        if (response.Type == ResponseType.ERROR)
        {
            string err = response.ErrorMessage;
            throw new HospitalException(err);
        }

        return DTOUtils.getAdminDTO(response.Admin);
    }
    
    public HospitalModel.Section SearchSectionByName(string name, string password)
    {
        Request req = JsonProtocolUtils.CreateSearchSectionByNameRequest(name, password);
        SendRequest(req);
        Response response = ReadResponse();
        if (response.Type == ResponseType.ERROR)
        {
            string err = response.ErrorMessage;
            throw new HospitalException(err);
        }

        return DTOUtils.getSectionDTO(response.Section);
    }
    
    public HospitalModel.Pharmacy SearchPharmacyByName(string name, string password)
    {
        Request req = JsonProtocolUtils.CreateSearchPharmacyByNameRequest(name, password);
        SendRequest(req);
        Response response = ReadResponse();
        if (response.Type == ResponseType.ERROR)
        {
            string err = response.ErrorMessage;
            throw new HospitalException(err);
        }

        return DTOUtils.getPharmacyDTO(response.Pharmacy);
    }
    
    public Drug FindDrugByName(string name, float price, string description)
    {
        Request req = JsonProtocolUtils.CreateFindDrugByName(name, price, description);
        SendRequest(req);
        Response response = ReadResponse();
        if (response.Type == ResponseType.ERROR)
        {
            string err = response.ErrorMessage;
            throw new HospitalException(err);
        }

        return DTOUtils.FromDrugDTO(response.Drug);
    }

    public HospitalModel.Admin AddAdmin(HospitalModel.Admin admin, IHospitalObserver client)
    {
        Request req = JsonProtocolUtils.CreateAddAdminRequest(admin);
        SendRequest(req);
        Response response = ReadResponse();
        if (response.Type == ResponseType.ERROR)
        {
            string err = response.ErrorMessage;
            throw new HospitalException(err);
            return null;
        }
        this.client = client;
        return admin;
    }
    
    public HospitalModel.Section AddSection(HospitalModel.Section section, IHospitalObserver client)
    {
        Request req = JsonProtocolUtils.CreateAddSectionRequest(section);
        SendRequest(req);
        Response response = ReadResponse();
        if (response.Type == ResponseType.ERROR)
        {
            string err = response.ErrorMessage;
            throw new HospitalException(err);
            return null;
        }
        this.client = client;
        return section;
    }
    
    public HospitalModel.Pharmacy AddPharmacy(HospitalModel.Pharmacy pharmacy, IHospitalObserver client)
    {
        Request req = JsonProtocolUtils.CreateAddPharmacyRequest(pharmacy);
        SendRequest(req);
        Response response = ReadResponse();
        if (response.Type == ResponseType.ERROR)
        {
            string err = response.ErrorMessage;
            throw new HospitalException(err);
            return null;
        }
        this.client = client;
        return pharmacy;
    }

    public bool EmailExists(string email)
    {
        InitializeConnection();
        Request req = JsonProtocolUtils.CreateEmailExistsRequest(email);
        SendRequest(req);
        Response response = ReadResponse();
    
        if (response.Type == ResponseType.ERROR)
        {
            throw new HospitalException(response.ErrorMessage);
        }

        return response.EmailExists;
    }
    
    public void LogoutAdmin(HospitalModel.Admin admin, IHospitalObserver client)
    {
        Request req = JsonProtocolUtils.CreateLogoutAdminRequest(admin);
        SendRequest(req);
        Response response = ReadResponse();
        if (response.Type == ResponseType.ERROR)
        {
            string err = response.ErrorMessage;
            throw new HospitalException(err);
        }
    }
    public void LogoutSection(HospitalModel.Section section, IHospitalObserver client)
    {
        Request req = JsonProtocolUtils.CreateLogoutSectionRequest(section);
        SendRequest(req);
        Response response = ReadResponse();
        if (response.Type == ResponseType.ERROR)
        {
            string err = response.ErrorMessage;
            throw new HospitalException(err);
        }
    }
    public void LogoutPharmacy(HospitalModel.Pharmacy pharmacy, IHospitalObserver client)
    {
        Request req = JsonProtocolUtils.CreateLogoutPharmacyRequest(pharmacy);
        SendRequest(req);
        Response response = ReadResponse();
        if (response.Type == ResponseType.ERROR)
        {
            string err = response.ErrorMessage;
            throw new HospitalException(err);
        }
    }
    
    public Drug[] GetAllDrugs()
    {
        Request req = JsonProtocolUtils.CreateGetAllDrugsRequest();
        SendRequest(req);
        Response response = ReadResponse();
        if (response.Type == ResponseType.ERROR)
        {
            string err = response.ErrorMessage;
            throw new HospitalException(err);
        }

        return DTOUtils.GetFromDTO(response.Drugs);
    }
    public Order[] GetAllOrders()
    {
        Request req = JsonProtocolUtils.CreateGetAllOrdersRequest();
        SendRequest(req);
        Response response = ReadResponse();
        if (response.Type == ResponseType.ERROR)
        {
            string err = response.ErrorMessage;
            throw new HospitalException(err);
        }

        return DTOUtils.GetFromDTO(response.Orders);
    }
    public List<KeyValuePair<Order, List<OrderItem>>> GetPendingOrders()
    {
        Request req = JsonProtocolUtils.CreateGetPendingOrdersRequest();
        SendRequest(req);
        Response response = ReadResponse();
        if (response.Type == ResponseType.ERROR)
        {
            string err = response.ErrorMessage;
            throw new HospitalException(err);
        }

        if (response.OrderItems.Count == 0)
        {
            Console.WriteLine("Warning: response.OrderItems is null");
            return new List<KeyValuePair<Order, List<OrderItem>>>();
        }

        return DTOUtils.GetItemsFromDTO(response.OrderItems);
    }
    
    public Drug AddDrug(Drug drug)
    {
        Request req = JsonProtocolUtils.CreateAddDrugRequest(drug);
        SendRequest(req);
        Response response = ReadResponse();
        if (response.Type == ResponseType.ERROR)
        {
            string err = response.ErrorMessage;
            throw new HospitalException(err);
        }

        return drug;
    }
    
    public Drug DeleteDrug(Drug drug)
    {
        Request req = JsonProtocolUtils.CreateDeleteDrugRequest(drug);
        SendRequest(req);
        Response response = ReadResponse();
        if (response.Type == ResponseType.ERROR)
        {
            string err = response.ErrorMessage;
            throw new HospitalException(err);
        }
        return drug;
    }
    
    public Drug ModifyDrug(Drug drug)
    {
        Request req = JsonProtocolUtils.CreateModifyDrugRequest(drug);
        SendRequest(req);
        Response response = ReadResponse();
        if (response.Type == ResponseType.ERROR)
        {
            string err = response.ErrorMessage;
            throw new HospitalException(err);
        }
        return drug;
    }
    public Order AddOrder(Order order)
    {
        Request req = JsonProtocolUtils.CreateAddOrderRequest(order);
        SendRequest(req);
        Response response = ReadResponse();
        if (response.Type == ResponseType.ERROR)
        {
            string err = response.ErrorMessage;
            throw new HospitalException(err);
        }

        return DTOUtils.FromOrderDTO(response.Order);
    }
    public ICollection<OrderItem> AddOrderItem(ICollection<OrderItem> orderItems)
    {
        Request req = JsonProtocolUtils.CreateAddOrderItemRequest(orderItems);
        SendRequest(req);
        Response response = ReadResponse();
        if (response.Type == ResponseType.ERROR)
        {
            string err = response.ErrorMessage;
            throw new HospitalException(err);
        }

        return orderItems;
    }
    public List<KeyValuePair<Order, List<OrderItem>>> GetOrdersForSection(Section section)
    {
        Request req = JsonProtocolUtils.CreateGetOrdersForSectionRequest(section);
        SendRequest(req);
        Response response = ReadResponse();
        if (response.Type == ResponseType.ERROR)
        {
            string err = response.ErrorMessage;
            throw new HospitalException(err);
        }

        return DTOUtils.GetItemsFromDTO(response.OrderItems);
    }

    public Order FindOrderById(long orderId)
    {
        Request req = JsonProtocolUtils.CreateFindOrderByUdRequest(orderId);
        SendRequest(req);
        Response response = ReadResponse();
        if (response.Type == ResponseType.ERROR)
        {
            string err = response.ErrorMessage;
            throw new HospitalException(err);
        }

        return DTOUtils.FromOrderDTO(response.Order);
    }

    public OrderItem[] GetOrderItems(Order order)
    {
        Request req = JsonProtocolUtils.CreateGetOrderItems(order);
        SendRequest(req);
        Response response = ReadResponse();
        if (response.Type == ResponseType.ERROR)
        {
            string err = response.ErrorMessage;
            throw new HospitalException(err);
        }

        return DTOUtils.GetFromDTO(response.Items);
    }
    public Order ModifyOrder(Order order)
    {
        Request req = JsonProtocolUtils.CreateModifyOrderRequest(order);
        SendRequest(req);
        Response response = ReadResponse();
        if (response.Type == ResponseType.ERROR)
        {
            string err = response.ErrorMessage;
            throw new HospitalException(err);
        }
        return order;
    }

    public void CloseConnection()
    {
        finished = true;
        try
        {
            input?.Close();
            output?.Close();
            connection?.Close();
            client = null;
        }
        catch (Exception e)
        {
            Console.WriteLine("Error " + e);
        }
    }

    private void SendRequest(Request request)
    {
        string requestJson = JsonConvert.SerializeObject(request, Formatting.None);

        Console.WriteLine(requestJson);

        output.WriteLine(requestJson);
        output.Flush();
    }

    private Response ReadResponse()
    {
        Response response = null;
        try
        {
            response = qresponses.Take();
        }
        catch (InvalidOperationException e)
        {
            throw new HospitalException("Error reading response " + e);
        }

        if (response == null)
        {
            throw new HospitalException("Received null response from server.");
        }

        return response;
    }

    private void InitializeConnection()
    {
        try
        {
            connection = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            connection.Connect(host, port);
            NetworkStream networkStream = new NetworkStream(connection);
            output = new StreamWriter(networkStream);
            input = new StreamReader(networkStream);
            finished = false;
            StartReader();
        }
        catch (IOException e)
        {
            throw new HospitalException("Error initializing connection " + e);
        }
    }

    private void StartReader()
    {
        Thread tw = new Thread(new ReaderThread(this).Run);
        tw.Start();
    }
    
    private void HandleUpdate(Response response)
    {
        if (response.Type == ResponseType.NEW_DRUG)
        {
            Drug drug = DTOUtils.FromDrugDTO(response.Drug);
            try
            {
                client.DrugAdded(drug);
            }
            catch (HospitalException e)
            {
                Console.WriteLine(e.StackTrace);
            }
        }
        if (response.Type == ResponseType.ORDER_MODIFIED)
        {
            Order order = DTOUtils.FromOrderDTO(response.Order);
            try
            {
                client.OrderModified(order);
            }
            catch (HospitalException e)
            {
                Console.WriteLine(e.StackTrace);
            }
        }
    }
    
    private bool IsUpdate(Response response)
    {
        return response.Type == ResponseType.NEW_DRUG || response.Type == ResponseType.ORDER_MODIFIED;
    }

    private class ReaderThread
    {
        private HospitalJsonProxy outerClass;

        public ReaderThread(HospitalJsonProxy outerClass)
        {
            this.outerClass = outerClass;
        }

        public void Run()
        {
            while (!outerClass.finished)
            {
                try
                {
                    string responseLine = outerClass.input.ReadLine();
                    if (responseLine == null)
                        break;

                    Console.WriteLine("Received response " + responseLine);

                    // Deserializarea folosind Newtonsoft.Json
                    Response response = JsonConvert.DeserializeObject<Response>(responseLine);
        
                    if (response == null)
                    {
                        Console.WriteLine("Invalid response from the server (Proxy)!");
                        continue;
                    }

                    if (outerClass.IsUpdate(response))
                    {
                        outerClass.HandleUpdate(response);
                    }
                    else
                    {
                        try
                        {
                            outerClass.qresponses.Add(response);
                        }
                        catch (InvalidOperationException e)
                        {
                            Console.WriteLine(e.StackTrace);
                        }
                    }
                }
                catch (IOException e)
                {
                    Console.WriteLine("Reading error " + e);
                    outerClass.finished = true;
                }
            }
        }

    }
}