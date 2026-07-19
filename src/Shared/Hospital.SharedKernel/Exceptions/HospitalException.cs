namespace Hospital.SharedKernel.Exceptions;

public abstract class HospitalException : Exception
{
    protected HospitalException(string message)
        : base(message)
    {
    }

    protected HospitalException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
