namespace Lab5.Application.Models.Users;

public record User(long Id, string Username, string Pin, long Balance, UserRole Role);