using FluentValidation.TestHelper;
using Payment.Application.Features.Merchants.Commands.CreateMerchant;
using Payment.Contract.V1.Merchants;
using Xunit;

namespace Payment.Api.Tests.Features.Merchants;

public class CreateMerchantCommandValidatorTests
{
    private readonly CreateMerchantCommandValidator _validator;

    public CreateMerchantCommandValidatorTests()
    {
        _validator = new CreateMerchantCommandValidator();
    }

    [Fact]
    public void Should_Have_Error_When_Name_Is_Empty()
    {
        var request = CreateRequest(name: "");
        var command = new CreateMerchantCommand(request);
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Request.Name);
    }

    [Fact]
    public void Should_Have_Error_When_TaxId_Is_Invalid_Length()
    {
        var request = CreateRequest(taxId: "123");
        var command = new CreateMerchantCommand(request);
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Request.TaxId);
    }

    [Fact]
    public void Should_Not_Have_Error_When_TaxId_Is_Valid()
    {
        var request = CreateRequest(taxId: "12345678901"); // 11 digits
        var command = new CreateMerchantCommand(request);
        var result = _validator.TestValidate(command);
        result.ShouldNotHaveValidationErrorFor(x => x.Request.TaxId);
    }

    [Fact]
    public void Should_Have_Error_When_Mcc_Is_Invalid()
    {
        var request = CreateRequest(mcc: "123"); // 3 digits
        var command = new CreateMerchantCommand(request);
        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Request.Mcc);
    }

    [Fact]
    public void Should_Not_Have_Error_When_Mcc_Is_Valid()
    {
        var request = CreateRequest(mcc: "5411");
        var command = new CreateMerchantCommand(request);
        var result = _validator.TestValidate(command);
        result.ShouldNotHaveValidationErrorFor(x => x.Request.Mcc);
    }

    private CreateMerchantRequest CreateRequest(
        string name = "Test Merchant",
        string taxId = "1234567890",
        string mcc = "5411",
        string email = "test@example.com",
        string list = "")
    {
        return new CreateMerchantRequest(
            name,
            taxId,
            email,
            "5551234567",
            mcc,
            "Istanbul",
            "Sisli",
            "Test Address",
            false,
            "https://example.com"
        );
    }
}
