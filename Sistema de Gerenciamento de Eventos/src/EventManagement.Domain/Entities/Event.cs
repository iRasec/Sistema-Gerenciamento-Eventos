using System.Diagnostics.CodeAnalysis;
using EventManagement.Domain.Guards;

namespace EventManagement.Domain.Entities;

/// <summary>
/// Representa um evento (conferência, workshop, seminário).
/// </summary>
public class Event
{
    private Venue? _venue;
    private string _eventCode = string.Empty;
    private string _requirements = string.Empty;
    private string _notes = string.Empty;

    /// <summary>
    /// Identificador único do evento.
    /// </summary>
    public int EventId { get; }

    /// <summary>
    /// Título do evento.
    /// </summary>
    public string Title { get; }

    /// <summary>
    /// Código único do evento.
    /// Nunca retorna null - retorna string vazia se não definido.
    /// </summary>
    [DisallowNull]
    public string EventCode
    {
        get => _eventCode;
        private set => _eventCode = value ?? string.Empty;
    }

    /// <summary>
    /// Data do evento.
    /// </summary>
    public DateTime EventDate { get; }

    /// <summary>
    /// Duração do evento.
    /// </summary>
    public TimeSpan Duration { get; }

    /// <summary>
    /// Local do evento.
    /// Usa lazy loading - carrega Venue.Default se não foi definido.
    /// </summary>
    [MemberNotNull(nameof(_venue))]
    public Venue Venue
    {
        get
        {
            _venue ??= Venue.Default;
            return _venue;
        }
        set
        {
            Guard.AgainstNull(value, nameof(Venue));
            _venue = value;
        }
    }

    /// <summary>
    /// Palestrante principal (opcional).
    /// </summary>
    public Speaker? MainSpeaker { get; private set; }

    /// <summary>
    /// Descrição do evento (opcional).
    /// </summary>
    public string? Description { get; private set; }

    /// <summary>
    /// Requisitos para participação.
    /// Aceita null mas sempre retorna string vazia se não definido.
    /// </summary>
    [AllowNull]
    public string Requirements
    {
        get => _requirements;
        set => _requirements = value ?? string.Empty;
    }

    /// <summary>
    /// Observações gerais sobre o evento.
    /// Aceita null mas sempre retorna string vazia se não definido.
    /// </summary>
    [AllowNull]
    public string Notes
    {
        get => _notes;
        set => _notes = value ?? string.Empty;
    }

    /// <summary>
    /// Construtor do evento com validações.
    /// </summary>
    /// <param name="eventId">ID do evento (deve ser >= 1).</param>
    /// <param name="title">Título do evento (não pode ser nulo ou vazio).</param>
    /// <param name="eventDate">Data do evento (não pode ser no passado).</param>
    /// <param name="duration">Duração do evento (deve ser >= 30 minutos).</param>
    /// <exception cref="ArgumentOutOfRangeException">Lançada quando EventId é inválido.</exception>
    /// <exception cref="ArgumentException">Lançada quando Title, EventDate ou Duration são inválidos.</exception>
    public Event(int eventId, string title, DateTime eventDate, TimeSpan duration)
    {
        Guard.AgainstNegativeOrZero(eventId, nameof(eventId));
        Guard.AgainstNullOrEmpty(title, nameof(title));
        Guard.AgainstPastDate(eventDate, nameof(eventDate));

        if (duration < TimeSpan.FromMinutes(30))
            throw new ArgumentException("Duration must be at least 30 minutes.", nameof(duration));

        EventId = eventId;
        Title = title;
        EventDate = eventDate;
        Duration = duration;
        EventCode = string.Empty;
    }

    /// <summary>
    /// Define o código do evento.
    /// Remove espaços no início e fim.
    /// </summary>
    /// <param name="code">Código do evento (não pode ser nulo).</param>
    /// <exception cref="ArgumentNullException">Lançada quando o código é nulo.</exception>
    public void SetEventCode(string code)
    {
        Guard.AgainstNull(code, nameof(code));
        EventCode = code.Trim();
    }

    /// <summary>
    /// Define a descrição do evento.
    /// Aceita null, vazio ou espaços - nesses casos, Description será null.
    /// </summary>
    /// <param name="description">Descrição do evento.</param>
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
    /// Atribui o palestrante principal do evento.
    /// </summary>
    /// <param name="speaker">Palestrante principal (não pode ser nulo).</param>
    /// <exception cref="ArgumentNullException">Lançada quando o speaker é nulo.</exception>
    public void AssignMainSpeaker(Speaker speaker)
    {
        Guard.AgainstNull(speaker, nameof(speaker));
        MainSpeaker = speaker;
    }

    /// <summary>
    /// Retorna representação em string do evento.
    /// </summary>
    public override string ToString()
    {
        var codeInfo = !string.IsNullOrEmpty(EventCode) ? $" [{EventCode}]" : string.Empty;
        var dateInfo = EventDate.ToString("dd/MM/yyyy HH:mm");
        var durationInfo = Duration.Hours > 0 
            ? $"{Duration.Hours}h{Duration.Minutes:D2}min" 
            : $"{Duration.Minutes}min";

        return $"Event #{EventId}{codeInfo}: {Title}\n" +
               $"  Data: {dateInfo} | Duração: {durationInfo}\n" +
               $"  Local: {Venue.Name}";
    }
}
