using AuthServer._Server.Core.Models;
using AuthServer._Server.Core.Services;
using AuthServer._Server.Network;

{
    Console.WriteLine("Hello World!");

    // var config = ServerConfig.Load("AppSettings.json"); loadConfig
       
    IUserRepository userRepo = new UserRepository();
    var tokenService = new TokenService();
    IAuthService authService = new AuthService(userRepo, tokenService);
       
    var listener = new ServerPacketListener(7777, authService);

    Console.WriteLine("Starting AuthServer...");
    await listener.StartAsync();    
}
