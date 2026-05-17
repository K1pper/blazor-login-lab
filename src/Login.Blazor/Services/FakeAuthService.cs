namespace Login.Blazor.Services;

public class FakeAuthService : IAuthService
{
    public async Task<bool> LoginAsync(string email, string password)
    {
        await Task.Delay(1500);

        return email == "test@test.com"
            && password == "password";
    }
}