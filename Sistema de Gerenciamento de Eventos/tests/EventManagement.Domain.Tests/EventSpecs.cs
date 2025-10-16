using EventManagement.Domain.Entities;
using Xunit;

namespace EventManagement.Domain.Tests;

/// <summary>
/// Testes para a classe Event.
/// </summary>
public class EventSpecs
{
    private readonly DateTime _futureDate = DateTime.Now.AddMonths(1);

    [Fact]
    public void Constructor_WithValidData_ShouldCreateEvent()
    {
        // Arrange & Act
        var evento = new Event(1, ".NET Conference 2025", _futureDate, TimeSpan.FromHours(8));

        // Assert
        Assert.Equal(1, evento.EventId);
        Assert.Equal(".NET Conference 2025", evento.Title);
        Assert.Equal(_futureDate, evento.EventDate);
        Assert.Equal(TimeSpan.FromHours(8), evento.Duration);
        Assert.Equal(string.Empty, evento.EventCode);
        Assert.Null(evento.Description);
        Assert.Equal(string.Empty, evento.Requirements);
        Assert.Equal(string.Empty, evento.Notes);
        Assert.Null(evento.MainSpeaker);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-50)]
    public void Constructor_WithInvalidEventId_ShouldThrowException(int invalidId)
    {
        // Arrange & Act & Assert
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Event(invalidId, ".NET Conference", _futureDate, TimeSpan.FromHours(8)));

        Assert.Contains("must be greater than zero", exception.Message);
    }

    [Fact]
    public void Constructor_WithNullTitle_ShouldThrowException()
    {
        // Arrange & Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            new Event(1, null!, _futureDate, TimeSpan.FromHours(8)));

        Assert.Contains("cannot be null", exception.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    public void Constructor_WithEmptyOrWhitespaceTitle_ShouldThrowException(string invalidTitle)
    {
        // Arrange & Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            new Event(1, invalidTitle, _futureDate, TimeSpan.FromHours(8)));

        Assert.Contains("cannot be null, empty, or whitespace", exception.Message);
    }

    [Fact]
    public void Constructor_WithPastDate_ShouldThrowException()
    {
        // Arrange
        var pastDate = DateTime.Now.AddDays(-1);

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            new Event(1, ".NET Conference", pastDate, TimeSpan.FromHours(8)));

        Assert.Contains("cannot be in the past", exception.Message);
    }

    [Theory]
    [InlineData(29)]
    [InlineData(15)]
    [InlineData(0)]
    public void Constructor_WithDurationLessThan30Minutes_ShouldThrowException(int minutes)
    {
        // Arrange & Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            new Event(1, ".NET Conference", _futureDate, TimeSpan.FromMinutes(minutes)));

        Assert.Contains("must be at least 30 minutes", exception.Message);
    }

    [Fact]
    public void EventCode_InitialValue_ShouldBeEmptyString()
    {
        // Arrange & Act
        var evento = new Event(1, ".NET Conference", _futureDate, TimeSpan.FromHours(2));

        // Assert
        Assert.Equal(string.Empty, evento.EventCode);
        Assert.NotNull(evento.EventCode); // [DisallowNull] garante que nunca é null
    }

    [Fact]
    public void SetEventCode_WithValidCode_ShouldSetEventCode()
    {
        // Arrange
        var evento = new Event(1, ".NET Conference", _futureDate, TimeSpan.FromHours(2));

        // Act
        evento.SetEventCode("NETCONF2025");

        // Assert
        Assert.Equal("NETCONF2025", evento.EventCode);
    }

    [Fact]
    public void SetEventCode_WithWhitespace_ShouldTrimEventCode()
    {
        // Arrange
        var evento = new Event(1, ".NET Conference", _futureDate, TimeSpan.FromHours(2));

        // Act
        evento.SetEventCode("  NETCONF2025  ");

        // Assert
        Assert.Equal("NETCONF2025", evento.EventCode);
    }

    [Fact]
    public void SetEventCode_WithNull_ShouldThrowException()
    {
        // Arrange
        var evento = new Event(1, ".NET Conference", _futureDate, TimeSpan.FromHours(2));

        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() =>
            evento.SetEventCode(null!));

        Assert.Contains("cannot be null", exception.Message);
    }

    [Fact]
    public void SetDescription_WithValidText_ShouldSetDescription()
    {
        // Arrange
        var evento = new Event(1, ".NET Conference", _futureDate, TimeSpan.FromHours(2));

        // Act
        evento.SetDescription("Conferência anual sobre tecnologias .NET");

        // Assert
        Assert.Equal("Conferência anual sobre tecnologias .NET", evento.Description);
    }

    [Fact]
    public void SetDescription_WithNull_ShouldSetDescriptionToNull()
    {
        // Arrange
        var evento = new Event(1, ".NET Conference", _futureDate, TimeSpan.FromHours(2));
        evento.SetDescription("Initial description");

        // Act
        evento.SetDescription(null);

        // Assert
        Assert.Null(evento.Description);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\n")]
    public void SetDescription_WithEmptyOrWhitespace_ShouldSetDescriptionToNull(string emptyDesc)
    {
        // Arrange
        var evento = new Event(1, ".NET Conference", _futureDate, TimeSpan.FromHours(2));

        // Act
        evento.SetDescription(emptyDesc);

        // Assert
        Assert.Null(evento.Description);
    }

    [Fact]
    public void Requirements_WithNull_ShouldReturnEmptyString()
    {
        // Arrange
        var evento = new Event(1, ".NET Conference", _futureDate, TimeSpan.FromHours(2));

        // Act
        evento.Requirements = null;

        // Assert
        Assert.Equal(string.Empty, evento.Requirements);
        Assert.NotNull(evento.Requirements); // [AllowNull] permite null, mas retorna string vazia
    }

    [Fact]
    public void Requirements_WithValidValue_ShouldSetRequirements()
    {
        // Arrange
        var evento = new Event(1, ".NET Conference", _futureDate, TimeSpan.FromHours(2));

        // Act
        evento.Requirements = "Conhecimento básico em C#";

        // Assert
        Assert.Equal("Conhecimento básico em C#", evento.Requirements);
    }

    [Fact]
    public void Notes_WithNull_ShouldReturnEmptyString()
    {
        // Arrange
        var evento = new Event(1, ".NET Conference", _futureDate, TimeSpan.FromHours(2));

        // Act
        evento.Notes = null;

        // Assert
        Assert.Equal(string.Empty, evento.Notes);
        Assert.NotNull(evento.Notes); // [AllowNull] permite null, mas retorna string vazia
    }

    [Fact]
    public void Notes_WithValidValue_ShouldSetNotes()
    {
        // Arrange
        var evento = new Event(1, ".NET Conference", _futureDate, TimeSpan.FromHours(2));

        // Act
        evento.Notes = "Trazer notebook";

        // Assert
        Assert.Equal("Trazer notebook", evento.Notes);
    }

    [Fact]
    public void Venue_LazyLoading_ShouldLoadDefault()
    {
        // Arrange
        var evento = new Event(1, ".NET Conference", _futureDate, TimeSpan.FromHours(2));

        // Act
        var venue = evento.Venue;

        // Assert
        Assert.NotNull(venue);
        Assert.Equal("Online Event", venue.Name);
        Assert.Same(Venue.Default, venue); // Verifica que é a mesma instância de Default
    }

    [Fact]
    public void Venue_MultipleAccesses_ShouldReturnSameInstance()
    {
        // Arrange
        var evento = new Event(1, ".NET Conference", _futureDate, TimeSpan.FromHours(2));

        // Act
        var venue1 = evento.Venue;
        var venue2 = evento.Venue;

        // Assert
        Assert.Same(venue1, venue2);
    }

    [Fact]
    public void Venue_SetCustomVenue_ShouldReplaceDefault()
    {
        // Arrange
        var evento = new Event(1, ".NET Conference", _futureDate, TimeSpan.FromHours(2));
        var customVenue = new Venue(1, "Centro de Convenções", "Av. Principal, 100", 500);

        // Act
        evento.Venue = customVenue;

        // Assert
        Assert.Same(customVenue, evento.Venue);
        Assert.NotEqual("Online Event", evento.Venue.Name);
    }

    [Fact]
    public void AssignMainSpeaker_WithValidSpeaker_ShouldSetMainSpeaker()
    {
        // Arrange
        var evento = new Event(1, ".NET Conference", _futureDate, TimeSpan.FromHours(2));
        var speaker = new Speaker(1, "João Silva", "joao@email.com");

        // Act
        evento.AssignMainSpeaker(speaker);

        // Assert
        Assert.Same(speaker, evento.MainSpeaker);
    }

    [Fact]
    public void AssignMainSpeaker_WithNull_ShouldThrowException()
    {
        // Arrange
        var evento = new Event(1, ".NET Conference", _futureDate, TimeSpan.FromHours(2));

        // Act & Assert
        var exception = Assert.Throws<ArgumentNullException>(() =>
            evento.AssignMainSpeaker(null!));

        Assert.Contains("cannot be null", exception.Message);
    }

    [Fact]
    public void MainSpeaker_InitialValue_ShouldBeNull()
    {
        // Arrange & Act
        var evento = new Event(1, ".NET Conference", _futureDate, TimeSpan.FromHours(2));

        // Assert
        Assert.Null(evento.MainSpeaker);
    }

    [Fact]
    public void ToString_ShouldFormatCorrectly()
    {
        // Arrange
        var evento = new Event(1, ".NET Conference", _futureDate, TimeSpan.FromHours(8));
        evento.SetEventCode("NETCONF2025");

        // Act
        var result = evento.ToString();

        // Assert
        Assert.Contains("Event #1", result);
        Assert.Contains("[NETCONF2025]", result);
        Assert.Contains(".NET Conference", result);
        Assert.Contains("8h00min", result);
    }
}
