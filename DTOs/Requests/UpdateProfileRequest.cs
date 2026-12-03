namespace TudoInclusoApi.DTOs.Requests;

public record UpdateProfileRequest(string? Name, string? Phone, string? ZipCode, string? Address, string? City, string? State);
