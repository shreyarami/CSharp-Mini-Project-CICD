namespace MiniProject.Modules;

/// <summary>Validates demo credentials for the mini-project demonstration.</summary>
public class LoginService
{
    // Demo-only credentials. Do not store real passwords in source code.
    public bool Login(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            return false;

        return username == "admin" && password == "Admin@123";
    }
}
