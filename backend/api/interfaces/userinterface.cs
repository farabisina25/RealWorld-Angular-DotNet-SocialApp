namespace backend.interfaces;

public class CreateUserInterface
{
    public string? firstName {get; set;}
    public string? lastName {get; set;}
    public string? email {get; set;}
    public string? password {get; set;}
}

public class LoginInterface
{
    public string? email {get; set;}
    public string? password {get; set;}
}