namespace HospitalServices;

public class HospitalException : Exception
{
    public HospitalException():base() { }

    public HospitalException(String msg) : base(msg) { }

    public HospitalException(String msg, Exception ex) : base(msg, ex) { }

}