
using Moq;
using ViewContact.Bussiness.Services;
using ViewContact.DataAccess.Entities;
using ViewContact.DataAccess.Repositories;

namespace ViewContact.Tests;

public class ContactServiceTests
{
    [Fact]
    public async Task GetAllAsync_ReturnsAllContacts()
    {
        // Arrange
        var contacts = new List<Contact>
        {
            new Contact { Id = 1, Name = "Arun", Phone = "9876543210", Email = "arun@example.com" },
            new Contact { Id = 2, Name = "Priya", Phone = "9876543211", Email = "priya@example.com" }
        };

        var mockRepository = new Mock<IContactRepository>();

        mockRepository
            .Setup(repo => repo.GetAllAsync())
            .ReturnsAsync(contacts);

        var contactService = new ContactService(mockRepository.Object);

        // Act
        var result = await contactService.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal("Arun", result[0].Name);
        Assert.Equal("Priya", result[1].Name);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsContact_WhenContactExists()
    {
        // Arrange
        var contact = new Contact
        {
            Id = 1,
            Name = "Arun",
            Phone = "9876543210",
            Email = "arun@example.com"
        };

        var mockRepository = new Mock<IContactRepository>();

        mockRepository
            .Setup(repo => repo.GetByIdAsync(1))
            .ReturnsAsync(contact);

        var contactService = new ContactService(mockRepository.Object);

        // Act
        var result = await contactService.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Arun", result.Name);
    }

    [Fact]
    public async Task AddAsync_AddsContactAndSavesChanges()
    {
        // Arrange
        var contact = new Contact
        {
            Name = "Anu",
            Phone = "9876543212",
            Email = "anu@example.com"
        };

        var mockRepository = new Mock<IContactRepository>();

        var contactService = new ContactService(mockRepository.Object);

        // Act
        await contactService.AddAsync(contact);

        // Assert
        mockRepository.Verify(
            repo => repo.AddAsync(contact),
            Times.Once);

        mockRepository.Verify(
            repo => repo.SaveChangesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesContactAndSavesChanges()
    {
        // Arrange
        var contact = new Contact
        {
            Id = 1,
            Name = "Anu",
            Phone = "9876543212",
            Email = "anu@example.com"
        };

        var mockRepository = new Mock<IContactRepository>();
        var contactService = new ContactService(mockRepository.Object);

        // Act
        await contactService.UpdateAsync(contact);

        // Assert
        mockRepository.Verify(
            repo => repo.Update(contact),
            Times.Once);

        mockRepository.Verify(
            repo => repo.SaveChangesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_DeletesContactAndSavesChanges_WhenContactExists()
    {
        // Arrange
        var contact = new Contact
        {
            Id = 1,
            Name = "Anu",
            Phone = "9876543212",
            Email = "anu@example.com"
        };

        var mockRepository = new Mock<IContactRepository>();

        mockRepository
            .Setup(repo => repo.GetByIdAsync(1))
            .ReturnsAsync(contact);

        var contactService = new ContactService(mockRepository.Object);

        // Act
        await contactService.DeleteAsync(1);

        // Assert
        mockRepository.Verify(
            repo => repo.GetByIdAsync(1),
            Times.Once);

        mockRepository.Verify(
            repo => repo.Delete(contact),
            Times.Once);

        mockRepository.Verify(
            repo => repo.SaveChangesAsync(),
            Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_DoesNothing_WhenContactDoesNotExist()
    {
        // Arrange
        var mockRepository = new Mock<IContactRepository>();

        mockRepository
            .Setup(repo => repo.GetByIdAsync(99))
            .ReturnsAsync((Contact?)null);

        var contactService = new ContactService(mockRepository.Object);

        // Act
        await contactService.DeleteAsync(99);

        // Assert
        mockRepository.Verify(
            repo => repo.Delete(It.IsAny<Contact>()),
            Times.Never);

        mockRepository.Verify(
            repo => repo.SaveChangesAsync(),
            Times.Never);
    }


}
