using EventManagement.Domain.Entities;
using Xunit;

namespace EventManagement.Domain.Tests;

/// <summary>
/// Testes para a classe Speaker.
/// </summary>
public class SpeakerSpecs
{
    [Fact]
    public void Constructor_WithValidData_ShouldCreateSpeaker()
    {
        // Arrange & Act
        var speaker = new Speaker(1, "João Silva", "joao@email.com");

        // Assert
        Assert.Equal(1, speaker.SpeakerId);
        Assert.Equal("João Silva", speaker.FullName);
        Assert.Equal("joao@email.com", speaker.Email);
        Assert.Null(speaker.Biography);
        Assert.Equal(string.Empty, speaker.Company);
        Assert.Equal(string.Empty, speaker.LinkedInProfile);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-100)]
    public void Constructor_WithNegativeOrZeroSpeakerId_ShouldThrowException(int invalidId)
    {
        // Arrange & Act & Assert
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Speaker(invalidId, "João Silva", "joao@email.com"));

        Assert.Contains("must be greater than zero", exception.Message);
    }

    [Fact]
    public void Constructor_WithNullFullName_ShouldThrowException()
    {
        // Arrange & Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            new Speaker(1, null!, "joao@email.com"));

        Assert.Contains("cannot be null", exception.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    public void Constructor_WithEmptyOrWhitespaceFullName_ShouldThrowException(string invalidName)
    {
        // Arrange & Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            new Speaker(1, invalidName, "joao@email.com"));

        Assert.Contains("cannot be null, empty, or whitespace", exception.Message);
    }

    [Fact]
    public void Constructor_WithNullEmail_ShouldThrowException()
    {
        // Arrange & Act & Assert
        var exception = Assert.Throws<ArgumentException>(() =>
            new Speaker(1, "João Silva", null!));

        Assert.Contains("cannot be null", exception.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("invalidemail")]
    [InlineData("invalid.email.com")]
    public void Constructor_WithInvalidEmail_ShouldThrowException(string invalidEmail)
    {
        // Arrange & Act & Assert
        Assert.Throws<ArgumentException>(() =>
            new Speaker(1, "João Silva", invalidEmail));
    }

    [Fact]
    public void SetBiography_WithValidText_ShouldSetBiography()
    {
        // Arrange
        var speaker = new Speaker(1, "João Silva", "joao@email.com");

        // Act
        speaker.SetBiography("Especialista em C# com 10 anos de experiência");

        // Assert
        Assert.Equal("Especialista em C# com 10 anos de experiência", speaker.Biography);
    }

    [Fact]
    public void SetBiography_WithNull_ShouldSetBiographyToNull()
    {
        // Arrange
        var speaker = new Speaker(1, "João Silva", "joao@email.com");
        speaker.SetBiography("Initial biography");

        // Act
        speaker.SetBiography(null);

        // Assert
        Assert.Null(speaker.Biography);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\n")]
    public void SetBiography_WithEmptyOrWhitespace_ShouldSetBiographyToNull(string emptyBio)
    {
        // Arrange
        var speaker = new Speaker(1, "João Silva", "joao@email.com");

        // Act
        speaker.SetBiography(emptyBio);

        // Assert
        Assert.Null(speaker.Biography);
    }

    [Fact]
    public void Company_WithNull_ShouldReturnEmptyString()
    {
        // Arrange
        var speaker = new Speaker(1, "João Silva", "joao@email.com");

        // Act
        speaker.Company = null;

        // Assert
        Assert.Equal(string.Empty, speaker.Company);
    }

    [Fact]
    public void Company_WithValidValue_ShouldSetCompany()
    {
        // Arrange
        var speaker = new Speaker(1, "João Silva", "joao@email.com");

        // Act
        speaker.Company = "Tech Corp";

        // Assert
        Assert.Equal("Tech Corp", speaker.Company);
    }

    [Fact]
    public void LinkedInProfile_WithNull_ShouldReturnEmptyString()
    {
        // Arrange
        var speaker = new Speaker(1, "João Silva", "joao@email.com");

        // Act
        speaker.LinkedInProfile = null;

        // Assert
        Assert.Equal(string.Empty, speaker.LinkedInProfile);
    }

    [Fact]
    public void LinkedInProfile_WithValidValue_ShouldSetLinkedInProfile()
    {
        // Arrange
        var speaker = new Speaker(1, "João Silva", "joao@email.com");

        // Act
        speaker.LinkedInProfile = "https://linkedin.com/in/joaosilva";

        // Assert
        Assert.Equal("https://linkedin.com/in/joaosilva", speaker.LinkedInProfile);
    }

    [Fact]
    public void Equals_WithSameSpeakerId_ShouldReturnTrue()
    {
        // Arrange
        var speaker1 = new Speaker(1, "João Silva", "joao@email.com");
        var speaker2 = new Speaker(1, "Maria Santos", "maria@email.com");

        // Act
        var result = speaker1.Equals(speaker2);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void Equals_WithDifferentSpeakerId_ShouldReturnFalse()
    {
        // Arrange
        var speaker1 = new Speaker(1, "João Silva", "joao@email.com");
        var speaker2 = new Speaker(2, "João Silva", "joao@email.com");

        // Act
        var result = speaker1.Equals(speaker2);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void GetHashCode_WithSameSpeakerId_ShouldReturnSameHashCode()
    {
        // Arrange
        var speaker1 = new Speaker(1, "João Silva", "joao@email.com");
        var speaker2 = new Speaker(1, "Maria Santos", "maria@email.com");

        // Act
        var hash1 = speaker1.GetHashCode();
        var hash2 = speaker2.GetHashCode();

        // Assert
        Assert.Equal(hash1, hash2);
    }

    [Fact]
    public void ToString_WithoutCompany_ShouldFormatCorrectly()
    {
        // Arrange
        var speaker = new Speaker(1, "João Silva", "joao@email.com");

        // Act
        var result = speaker.ToString();

        // Assert
        Assert.Equal("Speaker #1: João Silva (joao@email.com)", result);
    }

    [Fact]
    public void ToString_WithCompany_ShouldIncludeCompany()
    {
        // Arrange
        var speaker = new Speaker(1, "João Silva", "joao@email.com");
        speaker.Company = "Tech Corp";

        // Act
        var result = speaker.ToString();

        // Assert
        Assert.Equal("Speaker #1: João Silva - Tech Corp (joao@email.com)", result);
    }
}
