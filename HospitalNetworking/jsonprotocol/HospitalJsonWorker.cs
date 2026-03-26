using System.Net.Sockets;
using System.Text.Json;
using System.Text.Json.Serialization;
using HospitalModel;
using HospitalNetworking.dto;
using HospitalServices;

namespace HospitalNetworking.jsonprotocol;

public class HospitalJsonWorker : IHospitalObserver
{
    private IHospitalServices server;
        private Socket connection;

        private StreamReader input;
        private StreamWriter output;
        private JsonSerializerOptions options;
        private volatile bool connected;

        public HospitalJsonWorker(IHospitalServices server, Socket connection)
        {
            this.server = server;
            this.connection = connection;
            options = new JsonSerializerOptions
            {
                Converters = { new JsonStringEnumConverter() }
            };
            try
            {
                NetworkStream networkStream = new NetworkStream(this.connection);
                output = new StreamWriter(networkStream);
                input = new StreamReader(networkStream);
                connected = true;
            }
            catch (IOException e)
            {
                Console.WriteLine(e.StackTrace);
            }
        }
        
        public void DrugAdded(Drug drug)
        {
            Response response = JsonProtocolUtils.CreateNewDrugResponse(drug);
            Console.WriteLine("Drug added " + drug);
            try
            {
                SendResponse(response);
            }
            catch (IOException e)
            {
                throw new HospitalException("Sending error: " + e);
            }
        }
        
        public void OrderModified(Order order)
        {
            Response response = JsonProtocolUtils.CreateOrderModifiedResponse(order);
            Console.WriteLine("Order " + order);
            try
            {
                SendResponse(response);
            }
            catch (IOException e)
            {
                throw new HospitalException("Sending error: " + e);
            }
        }

        public void Run()
        {
            while (connected)
            {
                try
                {
                    string requestLine = input.ReadLine();
                    if (requestLine == null)
                    {
                        Console.WriteLine("Client disconnected.");
                        connected = false;
                        break;
                    }

                    Console.WriteLine("Received request line: " + requestLine);
                    Request request = JsonSerializer.Deserialize<Request>(requestLine, options);
                    Response response = HandleRequest(request);
                    if (response != null)
                    {
                        SendResponse(response);
                    }
                }
                catch (IOException e)
                {
                    Console.WriteLine("[IO Exception] " + e.Message);
                    connected = false;
                }
                catch (Exception e)
                {
                    Console.WriteLine("[General Exception] " + e.Message);
                    connected = false;
                }

                Thread.Sleep(100); 
            }

            try
            {
                input?.Close();
                output?.Close();
                connection?.Close();
            }
            catch (IOException e)
            {
                Console.WriteLine("[Cleanup Error] " + e.Message);
            }
        }

        private static Response okResponse = JsonProtocolUtils.CreateOkResponse();

        private Response HandleRequest(Request request)
        {
            Response response = null;
            if (request.Type == RequestType.LOGIN_ADMIN)
            {
                Console.WriteLine("Login admin request..." + request.Type);
                HospitalModel.Admin admin = DTOUtils.getAdminDTO(request.Admin);
                try
                {
                    HospitalModel.Admin a = server.LoginAdmin(admin, this);
                    okResponse.Admin = DTOUtils.ToAdminDTO(a);
                    return okResponse;
                }
                catch (HospitalException e)
                {
                    return JsonProtocolUtils.CreateErrorResponse(e.Message);
                }
            }
            if (request.Type == RequestType.LOGIN_SECTION)
            {
                Console.WriteLine("Login section request..." + request.Type);
                HospitalModel.Section section = DTOUtils.getSectionDTO(request.Section);
                try
                {
                    HospitalModel.Section s = server.LoginSection(section, this);
                    okResponse.Section = DTOUtils.ToSectionDTO(s);
                    return okResponse;
                }
                catch (HospitalException e)
                {
                    return JsonProtocolUtils.CreateErrorResponse(e.Message);
                }
            }
            if (request.Type == RequestType.LOGIN_PHARMACY)
            {
                Console.WriteLine("Login pharmacy request..." + request.Type);
                HospitalModel.Pharmacy phamracy = DTOUtils.getPharmacyDTO(request.Pharmacy);
                try
                {
                    HospitalModel.Pharmacy p = server.LoginPharmacy(phamracy, this);
                    okResponse.Pharmacy = DTOUtils.ToPharmacyDTO(p);
                    return okResponse;
                }
                catch (HospitalException e)
                {
                    return JsonProtocolUtils.CreateErrorResponse(e.Message);
                }
            }
            if (request.Type == RequestType.SEARCH_ADMIN)
            {
                Console.WriteLine("Search admin request..." + request.Type);
                try
                {
                    HospitalModel.Admin a = server.SearchAdminByName(request.Name, request.Password);
                    return JsonProtocolUtils.CreateSearchAdminResponse(a);
                }
                catch (HospitalException e)
                {
                    return JsonProtocolUtils.CreateErrorResponse(e.Message);
                }
            }
            if (request.Type == RequestType.SEARCH_SECTION)
            {
                Console.WriteLine("Search section request..." + request.Type);
                try
                {
                    HospitalModel.Section s = server.SearchSectionByName(request.Name, request.Password);
                    return JsonProtocolUtils.CreateSearchSectionResponse(s);
                }
                catch (HospitalException e)
                {
                    return JsonProtocolUtils.CreateErrorResponse(e.Message);
                }
            }
            if (request.Type == RequestType.SEARCH_PHARMACY)
            {
                Console.WriteLine("Search pharmacy request..." + request.Type);
                try
                {
                    HospitalModel.Pharmacy p = server.SearchPharmacyByName(request.Name, request.Password);
                    return JsonProtocolUtils.CreateSearchPharmacyResponse(p);
                }
                catch (HospitalException e)
                {
                    return JsonProtocolUtils.CreateErrorResponse(e.Message);
                }
            }
            if (request.Type == RequestType.FIND_DRUG_BY_NAME)
            {
                Console.WriteLine("Find drug request..." + request.Type);
                try
                {
                    Drug drug = server.FindDrugByName(request.Name, request.Price, request.Description);
                    return JsonProtocolUtils.CreateFindDrugResponse(drug);
                }
                catch (HospitalException e)
                {
                    return JsonProtocolUtils.CreateErrorResponse(e.Message);
                }
            }
            if (request.Type == RequestType.ADD_ADMIN)
            {
                Console.WriteLine("Add admin request..." + request.Type);
                try
                {
                    HospitalModel.Admin a = server.AddAdmin(DTOUtils.getAdminDTO(request.Admin), this);
                    okResponse.Admin = DTOUtils.ToAdminDTO(a);
                    return okResponse;
                }
                catch (HospitalException e)
                {
                    return JsonProtocolUtils.CreateErrorResponse(e.Message);
                }
            }
            
            if (request.Type == RequestType.ADD_SECTION)
            {
                Console.WriteLine("Add section request..." + request.Type);
                try
                {
                    HospitalModel.Section s = server.AddSection(DTOUtils.getSectionDTO(request.Section), this);
                    okResponse.Section = DTOUtils.ToSectionDTO(s);
                    return okResponse;
                }
                catch (HospitalException e)
                {
                    return JsonProtocolUtils.CreateErrorResponse(e.Message);
                }
            }
            
            if (request.Type == RequestType.ADD_PHARMACY)
            {
                Console.WriteLine("Add pharmacy request..." + request.Type);
                try
                {
                    HospitalModel.Pharmacy p = server.AddPharmacy(DTOUtils.getPharmacyDTO(request.Pharmacy), this);
                    okResponse.Pharmacy = DTOUtils.ToPharmacyDTO(p);
                    return okResponse;
                }
                catch (HospitalException e)
                {
                    return JsonProtocolUtils.CreateErrorResponse(e.Message);
                }
            }

            if (request.Type == RequestType.EMAIL_EXISTS)
            {
                Console.WriteLine("Email exists request..." + request.Type);
                try
                {
                    bool exists = server.EmailExists(request.Name);
                    return JsonProtocolUtils.CreateEmailExistsResponse(exists);
                }
                catch (HospitalException e)
                {
                    return JsonProtocolUtils.CreateErrorResponse(e.Message);
                }
            }
            if (request.Type == RequestType.LOGOUT_ADMIN)
            {
                Console.WriteLine("Logout admin request..." + request.Type);
                HospitalModel.Admin admin = DTOUtils.getAdminDTO(request.Admin);
                try
                {
                    server.LogoutAdmin(admin, this);
                    connected = false;
                    return okResponse;
                }
                catch (HospitalException e)
                {
                    return JsonProtocolUtils.CreateErrorResponse(e.Message);
                }
            }
            if (request.Type == RequestType.LOGOUT_SECTION)
            {
                Console.WriteLine("Logout section request..." + request.Type);
                HospitalModel.Section section = DTOUtils.getSectionDTO(request.Section);
                try
                {
                    server.LogoutSection(section, this);
                    connected = false;
                    return okResponse;
                }
                catch (HospitalException e)
                {
                    return JsonProtocolUtils.CreateErrorResponse(e.Message);
                }
            }
            if (request.Type == RequestType.LOGOUT_PHARMACY)
            {
                Console.WriteLine("Logout pharmacy request..." + request.Type);
                HospitalModel.Pharmacy pharmacy = DTOUtils.getPharmacyDTO(request.Pharmacy);
                try
                {
                    server.LogoutPharmacy(pharmacy, this);
                    connected = false;
                    return okResponse;
                }
                catch (HospitalException e)
                {
                    return JsonProtocolUtils.CreateErrorResponse(e.Message);
                }
            }

            if (request.Type == RequestType.GET_ALL_DRUGS)
            {
                Console.WriteLine("Get all drugs request..." + request.Type);
                try
                {
                    Drug[] drugs = server.GetAllDrugs();
                    return JsonProtocolUtils.CreateGetAllDrugsResponse(drugs);
                }
                catch (HospitalException e)
                {
                    return JsonProtocolUtils.CreateErrorResponse(e.Message);
                }
            }
            if (request.Type == RequestType.GET_ALL_ORDERS)
            {
                Console.WriteLine("Get all orders request..." + request.Type);
                try
                {
                    Order[] orders = server.GetAllOrders();
                    return JsonProtocolUtils.CreateGetAllOrdersResponse(orders);
                }
                catch (HospitalException e)
                {
                    return JsonProtocolUtils.CreateErrorResponse(e.Message);
                }
            }
            if (request.Type == RequestType.GET_PENDING_ORDERS)
            {
                Console.WriteLine("Get pending orders request..." + request.Type);
                try
                {
                    List<KeyValuePair<Order, List<OrderItem>>> orders = server.GetPendingOrders();
                    if(orders.Count != 0)
                        Console.WriteLine("Get pending orders response..." + request.Type);
                    return JsonProtocolUtils.CreateGetPendingOrdersResponse(orders);
                }
                catch (HospitalException e)
                {
                    return JsonProtocolUtils.CreateErrorResponse(e.Message);
                }
            }
            if (request.Type == RequestType.ADD_DRUG)
            {
                Console.WriteLine("Add drug request..." + request.Type);
                try
                {
                    Drug drug = server.AddDrug(DTOUtils.FromDrugDTO(request.Drug));
                    return okResponse;
                }
                catch (HospitalException e)
                {
                    return JsonProtocolUtils.CreateErrorResponse(e.Message);
                }
            }
            if (request.Type == RequestType.DELETE_DRUG)
            {
                Console.WriteLine("Delete drug request..." + request.Type);
                try
                {
                    Drug drug = server.DeleteDrug(DTOUtils.FromDrugDTO(request.Drug));
                    return okResponse;
                }
                catch (HospitalException e)
                {
                    return JsonProtocolUtils.CreateErrorResponse(e.Message);
                }
            }
            if (request.Type == RequestType.MODIFY_DRUG)
            {
                Console.WriteLine("Modify drug request..." + request.Type);
                try
                {
                    Drug drug = server.ModifyDrug(DTOUtils.FromDrugDTO(request.Drug));
                    okResponse.Drug = request.Drug;
                    return okResponse;
                }
                catch (HospitalException e)
                {
                    return JsonProtocolUtils.CreateErrorResponse(e.Message);
                }
            }
            if (request.Type == RequestType.ADD_ORDER)
            {
                Console.WriteLine("Add order request..." + request.Type);
                try
                {
                    Order order = server.AddOrder(DTOUtils.FromOrderDTO(request.Order));
                    okResponse.Order = DTOUtils.ToOrderDTO(order);
                    return okResponse;
                }
                catch (HospitalException e)
                {
                    return JsonProtocolUtils.CreateErrorResponse(e.Message);
                }
            }
            if (request.Type == RequestType.ADD_ORDER_ITEM)
            {
                Console.WriteLine("Add order item request..." + request.Type);
                try
                {
                    ICollection<OrderItem> orderItems = server.AddOrderItem(DTOUtils.GetFromDTO(request.OrderItems));
                    return okResponse;
                }
                catch (HospitalException e)
                {
                    return JsonProtocolUtils.CreateErrorResponse(e.Message);
                }
            }
            if (request.Type == RequestType.GET_ORDERS_FOR_SECTION)
            {
                Console.WriteLine("Get orders for section request..." + request.Type);
                try
                {
                    List<KeyValuePair<Order, List<OrderItem>>> orders = server.GetOrdersForSection(DTOUtils.getSectionDTO(request.Section));
                    return JsonProtocolUtils.CreateGetOrdersForSectionResponse(orders);
                }
                catch (HospitalException e)
                {
                    return JsonProtocolUtils.CreateErrorResponse(e.Message);
                }
            }
            if (request.Type == RequestType.FIND_ORDER_BY_ID)
            {
                Console.WriteLine("Find order by id request..." + request.Type);
                try
                {
                    Order order = server.FindOrderById(request.Id);
                    return JsonProtocolUtils.CreateFindOrderByIdResponse(order);
                }
                catch (HospitalException e)
                {
                    return JsonProtocolUtils.CreateErrorResponse(e.Message);
                }
            }
            if (request.Type == RequestType.GET_ORDER_ITEMS)
            {
                Console.WriteLine("Get order items request..." + request.Type);
                try
                {
                    OrderItem[] items = server.GetOrderItems(DTOUtils.FromOrderDTO(request.Order));
                    return JsonProtocolUtils.CreateGetOrderItemsResponse(items);
                }
                catch (HospitalException e)
                {
                    return JsonProtocolUtils.CreateErrorResponse(e.Message);
                }
            }
            if (request.Type == RequestType.MODIFY_ORDER)
            {
                Console.WriteLine("Modify order request..." + request.Type);
                try
                {
                    Order order = server.ModifyOrder(DTOUtils.FromOrderDTO(request.Order));
                    okResponse.Order = request.Order;
                    return okResponse;
                }
                catch (HospitalException e)
                {
                    return JsonProtocolUtils.CreateErrorResponse(e.Message);
                }
            }
            return response;
        }

        private void SendResponse(Response response)
        {
            string responseLine = JsonSerializer.Serialize(response, options);
            Console.WriteLine("Sending response " + responseLine);
            lock (output)
            {
                output.WriteLine(responseLine);
                output.Flush();
            }
        }
}