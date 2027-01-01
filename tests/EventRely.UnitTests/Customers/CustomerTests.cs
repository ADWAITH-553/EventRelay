
using EventRelay.Domain.Customers;
using Xunit;

namespace EventRely.UnitTests.Customers;

public class CustomerTests
{
    [Fact]
    public void CreateCustomer_WithValidDetails_ShouldCreateCustomer()
    {
        // Arrange
        var name = "Test Company";
        var email = "test@example.com";

        // Act
        var customer = new Customer(name, email);

        // Assert
        Assert.NotEqual(Guid.Empty, customer.Id);
        Assert.Equal(name, customer.Name);
        Assert.Equal(email, customer.Email);
        Assert.True(customer.IsActive);
        Assert.Equal(customer.CreatedAt, customer.UpdatedAt);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void CreateCustomer_WithInvalidName_ShouldThrowException(
        string? name)
    {
        Assert.ThrowsAny<ArgumentException>(() =>
            new Customer(name!, "test@example.com"));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void CreateCustomer_WithInvalidEmail_ShouldThrowException(
        string? email)
    {
        Assert.ThrowsAny<ArgumentException>(() =>
            new Customer("Test Company", email!));
    }

    [Fact]
    public void Deactivate_ShouldDeactivateCustomer()
    {
        var customer = new Customer(
            "Test Company", "test@example.com");

        customer.Deactivate();

        Assert.False(customer.IsActive);
    }

    [Fact]
    public void Activate_ShouldActivateCustomer()
    {
        var customer = new Customer(
            "Test Company", "test@example.com");

        customer.Deactivate();
        customer.Activate();

        Assert.True(customer.IsActive);
    }

    [Fact]
    public void ChangeName_ShouldUpdateCustomerName()
    {
        var customer = new Customer(
            "Old Company", "test@example.com");

        customer.ChangeName("New Company");

        Assert.Equal("New Company", customer.Name);
    }
}
