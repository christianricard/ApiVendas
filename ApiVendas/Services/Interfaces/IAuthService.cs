namespace ApiVendas.Services.Interfaces
{
    public interface IAuthService
    {
        Task RegistrarAsync(string email, string senha);
        Task<string> LoginAsync(string email, string senha);
    }
}
