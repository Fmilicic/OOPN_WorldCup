namespace WorldCup.Data.Exceptions;

public sealed class WorldCupDataException : Exception
{
    public WorldCupDataException(string message) : base(message)
    {
    }
    public WorldCupDataException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
