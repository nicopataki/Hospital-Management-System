using System.Net.Sockets;
using HospitalNetworking.jsonprotocol;
using HospitalServices;

namespace HospitalNetworking.utils;

public class HospitalJsonConcurrentServer : ConcurrentServer
{
    private IHospitalServices transportServer;

    public HospitalJsonConcurrentServer(int port, IHospitalServices transportServer) : base(port)
    {
        this.transportServer = transportServer;
        Console.WriteLine("Transport - TransportRpcConcurrentServer");
    }

    protected override Thread CreateWorker(Socket client)
    {
        //TransportClientRpcReflectionWorker worker = new TransportClientRpcReflectionWorker(transportServer, client);
        HospitalJsonWorker worker = new HospitalJsonWorker(transportServer, client);

        Thread tw = new Thread(worker.Run);
        return tw;
    }

    public override void Stop()
    {
        Console.WriteLine("Stopping services ...");
        base.Stop();
    }
}