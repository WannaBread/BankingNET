using Lab5.Application.Abstractions.Repositories;
using Lab5.Application.Contracts.Users;

namespace Lab5.Application.Users;

public class AdminService : IAdminService
{
    private readonly IAdminPasswordRepository _repository;

    public AdminService(IAdminPasswordRepository repository)
    {
        _repository = repository;
    }

    public AdminLoginResult Login(string password)
    {
        if (password == _repository.GetAdminPassword())
            return new AdminLoginResult.Success();
        return new AdminLoginResult.Failure();
    }
}