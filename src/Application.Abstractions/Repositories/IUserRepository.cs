using Lab5.Application.Models.Users;

namespace Lab5.Application.Abstractions.Repositories;

public interface IUserRepository
{
    User? FindUserByUsername(string username);

    void CreateUser(string username, string pin);

    void UpdateBalance(string username, long amount);
}