namespace TudoInclusoApi.DTOs.Responses;

public record PagedResponse<T>(List<T> Items, int Total, int Page, int PageSize);
