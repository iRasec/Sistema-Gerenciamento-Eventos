using EventManagement.Domain.Entities;
using Xunit;

namespace EventManagement.Domain.Tests;

/// <summary>
/// Testes para a classe Venue.
/// </summary>
public class VenueSpecs
{
    [Fact]
    public void Constructor_WithValidData_ShouldCreateVenue()
    {
        // Arrange & Act
        var venue = new Venue(1, "Centro de Convenções", "Av. Principal, 100", 500);

        // Assert
        Assert.Equal(1, venue.VenueId);
        Assert.Equal("Centro de Convenções", venue.Name);
        Assert.Equal("Av. Principal, 100", venue.Address);
        Assert.Equal(500, venue.Capacity);
        Assert.Null(venue.Description);
        Assert.Equal(string.Empty, venue.ParkingInfo);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-50)]
    public void Constructor_WithInvalidVenueId_ShouldThrowException(int invalidId)
    {
        // Arrange & Act & Assert
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Venue(invalidId, "Centro de Convenções", "Av. Principal, 100", 500));

        Assert.Contains("must be greater than zero", exception.Message);
    }

    [Fact]
    public void Constructor_WithNullName_ShouldThrowException()
    {
        // Arrange & Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            new Venue(1, null!, "Av. Principal, 100", 500));

        Assert.Contains("cannot be null", exception.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    public void Constructor_WithEmptyOrWhitespaceName_ShouldThrowException(string invalidName)
    {
        // Arrange & Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            new Venue(1, invalidName, "Av. Principal, 100", 500));

        Assert.Contains("cannot be null, empty, or whitespace", exception.Message);
    }

    [Fact]
    public void Constructor_WithNullAddress_ShouldThrowException()
    {
        // Arrange & Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            new Venue(1, "Centro de Convenções", null!, 500));

        Assert.Contains("cannot be null", exception.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\n")]
    public void Constructor_WithEmptyOrWhitespaceAddress_ShouldThrowException(string invalidAddress)
    {
        // Arrange & Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            new Venue(1, "Centro de Convenções", invalidAddress, 500));

        Assert.Contains("cannot be null, empty, or whitespace", exception.Message);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Constructor_WithZeroOrNegativeCapacity_ShouldThrowException(int invalidCapacity)
    {
        // Arrange & Act & Assert
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Venue(1, "Centro de Convenções", "Av. Principal, 100", invalidCapacity));

        Assert.Contains("must be greater than zero", exception.Message);
    }

    [Fact]
    public void SetDescription_WithValidText_ShouldSetDescription()
    {
        // Arrange
        var venue = new Venue(1, "Centro de Convenções", "Av. Principal, 100", 500);

        // Act
        venue.SetDescription("Moderno centro com infraestrutura completa");

        // Assert
        Assert.Equal("Moderno centro com infraestrutura completa", venue.Description);
    }

    [Fact]
    public void SetDescription_WithNull_ShouldSetDescriptionToNull()
    {
        // Arrange
        var venue = new Venue(1, "Centro de Convenções", "Av. Principal, 100", 500);
        venue.SetDescription("Initial description");

        // Act
        venue.SetDescription(null);

        // Assert
        Assert.Null(venue.Description);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\n")]
    public void SetDescription_WithEmptyOrWhitespace_ShouldSetDescriptionToNull(string emptyDesc)
    {
        // Arrange
        var venue = new Venue(1, "Centro de Convenções", "Av. Principal, 100", 500);

        // Act
        venue.SetDescription(emptyDesc);

        // Assert
        Assert.Null(venue.Description);
    }

    [Fact]
    public void ParkingInfo_WithNull_ShouldReturnEmptyString()
    {
        // Arrange
        var venue = new Venue(1, "Centro de Convenções", "Av. Principal, 100", 500);

        // Act
        venue.ParkingInfo = null;

        // Assert
        Assert.Equal(string.Empty, venue.ParkingInfo);
    }

    [Fact]
    public void ParkingInfo_WithValidValue_ShouldSetParkingInfo()
    {
        // Arrange
        var venue = new Venue(1, "Centro de Convenções", "Av. Principal, 100", 500);

        // Act
        venue.ParkingInfo = "Estacionamento gratuito para 200 veículos";

        // Assert
        Assert.Equal("Estacionamento gratuito para 200 veículos", venue.ParkingInfo);
    }

    [Fact]
    public void Default_ShouldReturnOnlineVenue()
    {
        // Arrange & Act
        var defaultVenue = Venue.Default;

        // Assert
        Assert.NotNull(defaultVenue);
        Assert.Equal("Online Event", defaultVenue.Name);
        Assert.Equal("Virtual", defaultVenue.Address);
        Assert.Equal(int.MaxValue, defaultVenue.Capacity);
    }

    [Fact]
    public void Default_CalledMultipleTimes_ShouldReturnSameInstance()
    {
        // Arrange & Act
        var venue1 = Venue.Default;
        var venue2 = Venue.Default;

        // Assert
        Assert.Same(venue1, venue2);
    }

    [Fact]
    public void Equals_WithSameVenueId_ShouldReturnTrue()
    {
        // Arrange
        var venue1 = new Venue(1, "Centro A", "Rua A, 100", 500);
        var venue2 = new Venue(1, "Centro B", "Rua B, 200", 300);

        // Act
        var result = venue1.Equals(venue2);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void Equals_WithDifferentVenueId_ShouldReturnFalse()
    {
        // Arrange
        var venue1 = new Venue(1, "Centro de Convenções", "Av. Principal, 100", 500);
        var venue2 = new Venue(2, "Centro de Convenções", "Av. Principal, 100", 500);

        // Act
        var result = venue1.Equals(venue2);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void GetHashCode_WithSameVenueId_ShouldReturnSameHashCode()
    {
        // Arrange
        var venue1 = new Venue(1, "Centro A", "Rua A, 100", 500);
        var venue2 = new Venue(1, "Centro B", "Rua B, 200", 300);

        // Act
        var hash1 = venue1.GetHashCode();
        var hash2 = venue2.GetHashCode();

        // Assert
        Assert.Equal(hash1, hash2);
    }

    [Fact]
    public void ToString_ShouldFormatCorrectly()
    {
        // Arrange
        var venue = new Venue(1, "Centro de Convenções", "Av. Principal, 100", 500);

        // Act
        var result = venue.ToString();

        // Assert
        Assert.Equal("Centro de Convenções - Av. Principal, 100 (Capacidade: 500)", result);
    }
}
