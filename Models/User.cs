using System;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace Conduit.Api.Models;

public class User
{
    [JsonIgnore]
    public int Id { get; set; }

    public required string Username { get; set; }

    public required string Email { get; set; }

    public string? Bio { get; set; } = null;

    public string? Image { get; set; } = null;
}

public class UserDb : DbContext
{
    public UserDb(DbContextOptions<UserDb> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
}

