using System.Diagnostics.CodeAnalysis;
using EventManagement.Domain.Guards;

namespace EventManagement.Domain.Entities;

/// <summary>
/// Representa o local onde um evento será realizado.
/// </summary>
public class Venue
{
    private static Venue? _default;
    private string _parkingInfo = string.Empty;

    /// <summary>
    /// Identificador único do local.
    /// </summary>
    public int VenueId { get; }

    /// <summary>
    /// Nome do local.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Endereço completo do local.
    /// </summary>
    public string Address { get; }

    /// <summary>
    /// Capacidade máxima de participantes.
    /// </summary>
    public int Capacity { get; }

    /// <summary>
    /// Descrição do local (opcional).
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Informações sobre estacionamento.
    /// Aceita null mas sempre retorna string vazia se não definido.
    /// </summary>
    [AllowNull]
    public string ParkingInfo 
    { 
        get => _parkingInfo; 
        set => _parkingInfo = value ?? string.Empty; 
    }

    /// <summary>
    /// Local padrão para eventos online.
    /// </summary>
    public static Venue Default => _default ??= CreateDefaultVenue();

    /// <summary>
    /// Cria a instância padrão de Venue para eventos online.
    /// </summary>
    private static Venue CreateDefaultVenue()
    {
        // Cria um Venue especial com ID 1000000 para representar "Online"
        return new Venue(1000000, "Online Event", "Virtual", int.MaxValue);
    }

    /// <summary>
    /// Construtor do local com validações.
    /// </summary>
    /// <param name="venueId">ID do local (deve ser >= 1).</param>
    /// <param name="name">Nome do local (não pode ser nulo ou vazio).</param>
    /// <param name="address">Endereço do local (não pode ser nulo ou vazio).</param>
    /// <param name="capacity">Capacidade máxima (deve ser > 0).</param>
    /// <exception cref="ArgumentOutOfRangeException">Lançada quando VenueId ou Capacity são inválidos.</exception>
    /// <exception cref="ArgumentException">Lançada quando Name ou Address são inválidos.</exception>
    public Venue(int venueId, string name, string address, int capacity)
    {
        Guard.AgainstNegativeOrZero(venueId, nameof(venueId));
        Guard.AgainstNullOrEmpty(name, nameof(name));
        Guard.AgainstNullOrEmpty(address, nameof(address));
        Guard.AgainstNegativeOrZero(capacity, nameof(capacity));

        VenueId = venueId;
        Name = name;
        Address = address;
        Capacity = capacity;
    }

    /// <summary>
    /// Define a descrição do local.
    /// Aceita null, vazio ou espaços - nesses casos, Description será null.
    /// </summary>
    /// <param name="description">Descrição do local.</param>
    public void SetDescription(string? description)
    {
        if (Guard.TryParseNonEmpty(description, out var validDescription))
        {
            Description = validDescription;
        }
        else
        {
            Description = null;
        }
    }

    /// <summary>
    /// Verifica igualdade entre locais baseado no VenueId.
    /// </summary>
    public override bool Equals(object? obj)
    {
        if (obj is not Venue other)
            return false;

        return VenueId == other.VenueId;
    }

    /// <summary>
    /// Retorna o hash code baseado no VenueId.
    /// </summary>
    public override int GetHashCode()
    {
        return VenueId.GetHashCode();
    }

    /// <summary>
    /// Retorna representação em string do local.
    /// </summary>
    public override string ToString()
    {
        return $"{Name} - {Address} (Capacidade: {Capacity})";
    }
}
