namespace TCMS.Domain.Contracts;

public interface IDbInitializer
{
    Task InitializeAsync();
}
