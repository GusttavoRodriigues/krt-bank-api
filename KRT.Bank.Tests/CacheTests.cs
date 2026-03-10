using FluentAssertions;
using KRT.Bank.Application.Interfaces;
using KRT.Bank.Domain.Entities;
using KRT.Bank.Infrastructure.Repositories;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace KRT.Bank.Tests;

public class CacheTests
{
    [Fact]
    public async Task CachedRepository_ShouldReturnCachedAccount_WhenGetByIdTwice()
    {
        // Arrange
        var mockRepo = new Mock<IAccountRepository>();
        var cache = new MemoryCache(new MemoryCacheOptions());
        var logger = new NullLogger<CachedAccountRepository>();

        var cachedRepo = new CachedAccountRepository(mockRepo.Object, cache, logger);

        var account = Account.Create("John Doe", "12345678909");

        mockRepo.Setup(r => r.GetByIdAsync(account.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(account);

        // Act
        var result1 = await cachedRepo.GetByIdAsync(account.Id);
        var result2 = await cachedRepo.GetByIdAsync(account.Id);

        // Assert
        AssertAccountsAreEqual(account, result1);
        AssertAccountsAreEqual(account, result2);

        mockRepo.Verify(r => r.GetByIdAsync(account.Id, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CachedRepository_ShouldInvalidateCache_WhenAccountUpdated()
    {
        // Arrange
        var mockRepo = new Mock<IAccountRepository>();
        var cache = new MemoryCache(new MemoryCacheOptions());
        var logger = new NullLogger<CachedAccountRepository>();

        var cachedRepo = new CachedAccountRepository(mockRepo.Object, cache, logger);

        var account = Account.Create("John Doe", "12345678909");

        mockRepo.Setup(r => r.GetByIdAsync(account.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(account);

        // Act 
        await cachedRepo.GetByIdAsync(account.Id);

        await cachedRepo.UpdateAsync(account, CancellationToken.None);

        await cachedRepo.GetByIdAsync(account.Id);

        // Assert
        mockRepo.Verify(r => r.GetByIdAsync(account.Id, It.IsAny<CancellationToken>()), Times.Exactly(2));
    }
    private void AssertAccountsAreEqual(Account expected, Account actual)
    {
        actual.Should().NotBeNull();
        actual.Id.Should().Be(expected.Id);
        actual.FullName.Should().Be(expected.FullName);
        actual.Cpf.Value.Should().Be(expected.Cpf.Value);
        actual.Status.Should().Be(expected.Status);
        actual.CreatedAt.Should().BeCloseTo(expected.CreatedAt, TimeSpan.FromSeconds(1));
    }
}