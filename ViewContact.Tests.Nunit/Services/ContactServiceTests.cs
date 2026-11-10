
using NUnit.Framework;
using Moq;
using ViewContact.Bussiness.Services;
using ViewContact.DataAccess.Repositories;
using ViewContact.DataAccess.Entities;

namespace ViewContact.Tests.NUnit.Services;

[TestFixture]
public class ContactServiceTests
{
    private Mock<IContactRepository> _mockRepository = null!;
    private ContactService _contactService = null!;

    [SetUp]
    public void Setup()
    {
        _mockRepository = new Mock<IContactRepository>();

        _contactService = new ContactService(
            _mockRepository.Object);
    }

    // 1. Get All Contacts
    [Test]
    public async Task GetAllAsync_ShouldReturnAllContacts()
    {
        // Arrange
        var contacts = new List<Contact>
        {
            new Contact
            {
                Id = 1,
                Name = "John",
                Phone = "9876543210",
                Email = "john@test.com"
            },
            new Contact
            {
                Id = 2,
                Name = "David",
                Phone = "9876543211",
                Email = "david@test.com"
            }
        };

        _mockRepository
            .Setup(repo => repo.GetAllAsync())
            .ReturnsAsync(contacts);

        // Act
        var result = await _contactService.GetAllAsync();

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result.Count, Is.EqualTo(2));

        _mockRepository.Verify(
            repo => repo.GetAllAsync(),
            Times.Once);
    }

    // 2. Get Contact By ID
    [Test]
    public async Task GetByIdAsync_ShouldReturnContact_WhenContactExists()
    {
        // Arrange
        var contact = new Contact
        {
            Id = 1,
            Name = "John",
            Phone = "9876543210",
            Email = "john@test.com"
        };

        _mockRepository
            .Setup(repo => repo.GetByIdAsync(1))
            .ReturnsAsync(contact);

        // Act
        var result = await _contactService.GetByIdAsync(1);

        // Assert
        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Id, Is.EqualTo(1));
        Assert.That(result.Name, Is.EqualTo("John"));

        _mockRepository.Verify(
            repo => repo.GetByIdAsync(1),
            Times.Once);
    }

    // 3. Add Contact
    [Test]
    public async Task AddAsync_ShouldAddContact_AndSaveChanges()
    {
        // Arrange
        var contact = new Contact
        {
            Name = "John",
            Phone = "9876543210",
            Email = "john@test.com"
        };

        _mockRepository
            .Setup(repo => repo.AddAsync(contact))
            .Returns(Task.CompletedTask);

        _mockRepository
            .Setup(repo => repo.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        // Act
        await _contactService.AddAsync(contact);

        // Assert
        _mockRepository.Verify(
            repo => repo.AddAsync(contact),
            Times.Once);

        _mockRepository.Verify(
            repo => repo.SaveChangesAsync(),
            Times.Once);
    }

    // 4. Update Contact
    [Test]
    public async Task UpdateAsync_ShouldUpdateContact_AndSaveChanges()
    {
        // Arrange
        var contact = new Contact
        {
            Id = 1,
            Name = "Updated John",
            Phone = "9876543210",
            Email = "john@test.com"
        };

        _mockRepository
            .Setup(repo => repo.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        // Act
        await _contactService.UpdateAsync(contact);

        // Assert
        _mockRepository.Verify(
            repo => repo.Update(contact),
            Times.Once);

        _mockRepository.Verify(
            repo => repo.SaveChangesAsync(),
            Times.Once);
    }

    // 5. Delete Existing Contact
    [Test]
    public async Task DeleteAsync_ShouldDeleteContact_WhenContactExists()
    {
        // Arrange
        var contact = new Contact
        {
            Id = 1,
            Name = "John",
            Phone = "9876543210",
            Email = "john@test.com"
        };

        _mockRepository
            .Setup(repo => repo.GetByIdAsync(1))
            .ReturnsAsync(contact);

        _mockRepository
            .Setup(repo => repo.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        // Act
        await _contactService.DeleteAsync(1);

        // Assert
        _mockRepository.Verify(
            repo => repo.GetByIdAsync(1),
            Times.Once);

        _mockRepository.Verify(
            repo => repo.Delete(contact),
            Times.Once);

        _mockRepository.Verify(
            repo => repo.SaveChangesAsync(),
            Times.Once);
    }

    // 6. Delete Non-Existing Contact
    [Test]
    public async Task DeleteAsync_ShouldNotDelete_WhenContactDoesNotExist()
    {
        // Arrange
        _mockRepository
            .Setup(repo => repo.GetByIdAsync(99))
            .ReturnsAsync((Contact?)null);

        // Act
        await _contactService.DeleteAsync(99);

        // Assert
        _mockRepository.Verify(
            repo => repo.Delete(It.IsAny<Contact>()),
            Times.Never);

        _mockRepository.Verify(
            repo => repo.SaveChangesAsync(),
            Times.Never);
    }
}
