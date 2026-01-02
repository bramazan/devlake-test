using Xunit;
using Payment.Infrastructure.Connectors.Nestpay;

namespace Payment.Infrastructure.Tests.Connectors;

public class NestPayHashHelperTests
{
    /// <summary>
    /// Test based on documentation example:
    /// clientId=100200127, amount=95.93, okurl/failUrl=http://localhost:8080/..., etc.
    /// Parameters should be sorted alphabetically.
    /// </summary>
    [Fact]
    public void CalculateHashV3Dynamic_SortsParametersAlphabetically()
    {
        // Arrange - parameters in random order
        var parameters = new Dictionary<string, string>
        {
            { "clientid", "100200127" },
            { "amount", "95.93" },
            { "currency", "949" },
            { "rnd", "87954458746" },
            { "storetype", "3D" },
            { "trantype", "Auth" },
            { "okUrl", "http://localhost:8080/test/okUrl" },
            { "failUrl", "http://localhost:8080/test/failUrl" }
        };
        var storeKey = "TEST1234";

        // Act
        var (hash, plainText) = NestPayHashHelper.CalculateHashV3WithPlainText(parameters, storeKey);

        // Assert - parameters should be in alphabetical order
        // amount|clientid|currency|failUrl|okUrl|rnd|storetype|trantype|storeKey
        Assert.StartsWith("95.93|100200127|949|", plainText); // amount first, then clientid
        Assert.EndsWith("|TEST1234", plainText); // storeKey always at end
        Assert.NotEmpty(hash);
    }

    [Fact]
    public void CalculateHashV3_ExcludesOnlyEncodingAndHash()
    {
        // Arrange
        var parameters = new Dictionary<string, string>
        {
            { "encoding", "UTF-8" },  // Should be excluded
            { "hash", "somehash" },   // Should be excluded
            { "hashAlgorithm", "ver3" }, // Should be INCLUDED (per documentation)
            { "clientid", "12345" },
            { "amount", "100.00" }
        };
        var storeKey = "STOREKEY";

        // Act
        var (hash, plainText) = NestPayHashHelper.CalculateHashV3WithPlainText(parameters, storeKey);

        // Assert - encoding and hash should NOT be in plaintext
        Assert.DoesNotContain("UTF-8", plainText);
        Assert.DoesNotContain("somehash", plainText);
        
        // hashAlgorithm SHOULD be included (per documentation example)
        Assert.Contains("ver3", plainText);
        
        // Expected: amount|clientid|hashAlgorithm|storeKey
        Assert.Equal("100.00|12345|ver3|STOREKEY", plainText);
    }

    [Fact]
    public void CalculateHashV3Dynamic_EscapesPipeCharacter()
    {
        // Arrange
        var parameters = new Dictionary<string, string>
        {
            { "orderId", "ORDER|123" }  // Contains pipe
        };
        var storeKey = "KEY";

        // Act
        var (hash, plainText) = NestPayHashHelper.CalculateHashV3WithPlainText(parameters, storeKey);

        // Assert - pipe should be escaped
        Assert.Contains("ORDER\\|123", plainText);
    }

    [Fact]
    public void CalculateHashV3Dynamic_EscapesBackslashCharacter()
    {
        // Arrange - based on documentation example: ORDER-256712jbs\j6b|
        var parameters = new Dictionary<string, string>
        {
            { "orderId", "ORDER-256712jbs\\j6b|" }
        };
        var storeKey = "KEY";

        // Act
        var (hash, plainText) = NestPayHashHelper.CalculateHashV3WithPlainText(parameters, storeKey);

        // Assert - backslash and pipe should be escaped: ORDER-256712jbs\\j6b\|
        Assert.Contains("ORDER-256712jbs\\\\j6b\\|", plainText);
    }

    [Fact]
    public void CalculateHashV3Dynamic_CaseInsensitiveSort()
    {
        // Arrange - mixed case parameter names
        var parameters = new Dictionary<string, string>
        {
            { "ZZZ", "last" },
            { "aaa", "first" },
            { "BBB", "second" }
        };
        var storeKey = "KEY";

        // Act
        var (hash, plainText) = NestPayHashHelper.CalculateHashV3WithPlainText(parameters, storeKey);

        // Assert - should be sorted case-insensitively: aaa|BBB|ZZZ|KEY
        Assert.Equal("first|second|last|KEY", plainText);
    }

    [Fact]
    public void CalculateHashV3Dynamic_ProducesConsistentHash()
    {
        // Arrange
        var parameters = new Dictionary<string, string>
        {
            { "clientid", "100200127" },
            { "amount", "95.93" }
        };
        var storeKey = "TEST1234";

        // Act - calculate twice
        var hash1 = NestPayHashHelper.CalculateHashV3(parameters, storeKey);
        var hash2 = NestPayHashHelper.CalculateHashV3(parameters, storeKey);

        // Assert
        Assert.Equal(hash1, hash2);
        Assert.NotEmpty(hash1);
    }

    [Fact]
    public void CalculateHashV3Dynamic_EmptyInstallment_IncludedInHash()
    {
        // Arrange - empty installment should still be included (as empty string)
        var parameters = new Dictionary<string, string>
        {
            { "clientid", "100200127" },
            { "taksit", "" }  // Empty installment
        };
        var storeKey = "KEY";

        // Act
        var (hash, plainText) = NestPayHashHelper.CalculateHashV3WithPlainText(parameters, storeKey);

        // Assert - empty value still creates a separator position
        // clientid|taksit|storeKey -> 100200127||KEY
        Assert.Equal("100200127||KEY", plainText);
    }
}
