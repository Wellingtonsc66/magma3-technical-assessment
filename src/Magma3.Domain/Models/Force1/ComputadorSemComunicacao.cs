namespace Magma3.Domain.Models.Force1;

public sealed record ComputadorSemComunicacao(
    string? Id,
    string? Nome,
    DateTimeOffset? DataUltimaComunicacao,
    int DiasSemComunicacao);
