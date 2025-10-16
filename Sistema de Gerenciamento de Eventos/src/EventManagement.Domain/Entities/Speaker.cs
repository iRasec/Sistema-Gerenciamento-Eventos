using System.Diagnostics.CodeAnalysis;
using EventManagement.Domain.Guards;

namespace EventManagement.Domain.Entities;

/// <summary>
/// Representa um palestrante em um evento.
/// </summary>
public class Speaker
{
    private string _company = string.Empty;
    private string _linkedInProfile = string.Empty;

    /// <summary>
    /// Identificador único do palestrante.
    /// </summary>
    public int SpeakerId { get; }

    /// <summary>
    /// Nome completo do palestrante.
    /// </summary>
    public string FullName { get; }

    /// <summary>
    /// Email de contato do palestrante.
    /// </summary>
    public string Email { get; }

    /// <summary>
    /// Biografia do palestrante (opcional).
    /// </summary>
    public string? Biography { get; private set; }

    /// <summary>
    /// Empresa onde o palestrante trabalha.
    /// Aceita null mas sempre retorna string vazia se não definido.
    /// </summary>
    [AllowNull]
    public string Company 
    { 
        get => _company; 
        set => _company = value ?? string.Empty; 
    }

    /// <summary>
    /// URL do perfil do LinkedIn do palestrante.
    /// Aceita null mas sempre retorna string vazia se não definido.
    /// </summary>
    [AllowNull]
    public string LinkedInProfile 
    { 
        get => _linkedInProfile; 
        set => _linkedInProfile = value ?? string.Empty; 
    }

    /// <summary>
    /// Construtor do palestrante com validações.
    /// </summary>
    /// <param name="speakerId">ID do palestrante (deve ser >= 1).</param>
    /// <param name="fullName">Nome completo (não pode ser nulo ou vazio).</param>
    /// <param name="email">Email de contato (não pode ser nulo ou vazio, deve conter '@').</param>
    /// <exception cref="ArgumentOutOfRangeException">Lançada quando o SpeakerId é inválido.</exception>
    /// <exception cref="ArgumentException">Lançada quando FullName ou Email são inválidos.</exception>
    public Speaker(int speakerId, string fullName, string email)
    {
        Guard.AgainstNegativeOrZero(speakerId, nameof(speakerId));
        Guard.AgainstNullOrEmpty(fullName, nameof(fullName));
        Guard.AgainstNullOrEmpty(email, nameof(email));

        if (!Guard.IsValidEmail(email))
            throw new ArgumentException("Email must contain '@' character.", nameof(email));

        SpeakerId = speakerId;
        FullName = fullName;
        Email = email;
    }

    /// <summary>
    /// Define a biografia do palestrante.
    /// Aceita null, vazio ou espaços - nesses casos, Biography será null.
    /// </summary>
    /// <param name="biography">Biografia do palestrante.</param>
    public void SetBiography(string? biography)
    {
        if (Guard.TryParseNonEmpty(biography, out var validBiography))
        {
            Biography = validBiography;
        }
        else
        {
            Biography = null;
        }
    }

    /// <summary>
    /// Verifica igualdade entre palestrantes baseado no SpeakerId.
    /// </summary>
    public override bool Equals(object? obj)
    {
        if (obj is not Speaker other)
            return false;

        return SpeakerId == other.SpeakerId;
    }

    /// <summary>
    /// Retorna o hash code baseado no SpeakerId.
    /// </summary>
    public override int GetHashCode()
    {
        return SpeakerId.GetHashCode();
    }

    /// <summary>
    /// Retorna representação em string do palestrante.
    /// </summary>
    public override string ToString()
    {
        var companyInfo = !string.IsNullOrEmpty(Company) ? $" - {Company}" : string.Empty;
        return $"Speaker #{SpeakerId}: {FullName}{companyInfo} ({Email})";
    }
}
