
namespace EventRelay.Domain.Customers;

public class Customer
{
    public virtual Guid Id { get; protected set; }

    public virtual string Name { get; protected set; } = null!;

    public virtual string Email { get; protected set; } = null!;

    public virtual bool IsActive { get; protected set; }

    public virtual DateTime CreatedAt { get; protected set; }

    public virtual DateTime UpdatedAt { get; protected set; }

    protected Customer()
    {
    }

    public Customer(string name, string email)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(email);

        if (name.Length > 200)
            throw new ArgumentException(
                "Customer name cannot exceed 200 characters.",
                nameof(name));

        if (email.Length > 255)
            throw new ArgumentException(
                "Email cannot exceed 255 characters.",
                nameof(email));

        Id = Guid.CreateVersion7();
        Name = name;
        Email = email;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = CreatedAt;
    }
    public virtual void ChangeName(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        if (name.Length > 200)
            throw new ArgumentException(
                "Customer name cannot exceed 200 characters.",
                nameof(name));

        if (Name == name)
            return;

        Name = name;
        UpdatedAt = DateTime.UtcNow;
    }

    public virtual void ChangeEmail(string email)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(email);

        if (email.Length > 255)
            throw new ArgumentException(
                "Email cannot exceed 255 characters.",
                nameof(email));

        if (Email == email)
            return;

        Email = email;
        UpdatedAt = DateTime.UtcNow;
    }

    public virtual void Deactivate()
    {
        if (!IsActive)
            return;

        IsActive = false;
        UpdatedAt = DateTime.UtcNow;
    }

    public virtual void Activate()
    {
        if (IsActive)
            return;

        IsActive = true;
        UpdatedAt = DateTime.UtcNow;
    }
}
