namespace KosKita.Api.Dtos;

public record FasilitasRequest(
    string NamaFasilitas
);

public record FasilitasResponse(
    int Id,
    string NamaFasilitas
);