var authManager = new AuthManager();
var secureContentManager = new SecureContentManager(authManager);

Console.WriteLine("Sinple Token-Based Authentication App");
while(true) {
    Console.WriteLine("Choose option: ");
    Console.WriteLine("1.Register");
    Console.WriteLine("2.Login");
    Console.WriteLine("3.Access secure content");
    Console.WriteLine("4.Exit");
    string choice = Console.ReadLine();
    switch (choice)
    {
        case "1":
        authManager.Register();
        break;
        case "2":
        authManager.Login();
        break;
        case "3":
secureContentManager.AccessSecureContent();
break;
        case "4":
        return;
        default: 
        Console.WriteLine("Invalid Choice");
        break;
    }
}