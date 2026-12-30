using System.ComponentModel.DataAnnotations;

namespace Al_shifa_pharmacy.dtos;

public class LoginDto
{
    [Required]
    public string Username { get; set; } = "";

    [Required]
    public string Password { get; set; } = "";
}

public class UserInputDto
{
    [Required, StringLength(50, MinimumLength = 3)]
    public string Username { get; set; } = "";

    [Required, MinLength(8)]
    public string Password { get; set; } = "";

    public string Role { get; set; } = "Cashier";
}