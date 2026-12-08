namespace Practica01.Dto;

public record AuthRequestDto(
    string email,
    string password
);

public record AuthResponseDto(
    string Token
);  