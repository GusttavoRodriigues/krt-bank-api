using AutoMapper;
using FluentAssertions;
using KRT.Bank.Application.DTOs;
using KRT.Bank.Application.Interfaces;
using KRT.Bank.Application.Mappings;
using KRT.Bank.Application.Services;
using KRT.Bank.Domain.Entities;
using KRT.Bank.Domain.Enums;
using KRT.Bank.Domain.Events;
using KRT.Bank.Domain.Exceptions;
using Moq;
using Xunit;

namespace KRT.Bank.Tests;

public class AccountServiceTests
{
    private readonly Mock<IAccountRepository> _mockRepository;
    private readonly Mock<IEventPublisher> _mockEventPublisher;
    private readonly IMapper _mapper;
    private readonly AccountService _service;

    public AccountServiceTests()
    {
        _mockRepository = new Mock<IAccountRepository>();
        _mockEventPublisher = new Mock<IEventPublisher>();

        var config = new MapperConfiguration(cfg => cfg.AddProfile<AccountProfile>());
        _mapper = config.CreateMapper();

        _service = new AccountService(
            _mockRepository.Object,
            _mockEventPublisher.Object,
            _mapper);
    }

    [Fact]
    public async Task CreateAccountAsync_WithValidData_ShouldCreateAccount()
    {
        // Arrange
        var request = new CreateAccountRequest("John Doe", "12345678909");

        _mockRepository.Setup(r => r.GetByCpfAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Account?)null);

        _mockRepository.Setup(r => r.AddAsync(It.IsAny<Account>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _service.CreateAccountAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.FullName.Should().Be(request.FullName);
        result.Cpf.Should().Be(request.Cpf);
        result.Status.Should().Be(AccountStatus.Active);

        _mockRepository.Verify(r => r.AddAsync(It.IsAny<Account>(), It.IsAny<CancellationToken>()), Times.Once);
        _mockEventPublisher.Verify(e => e.PublishAsync(It.IsAny<IDomainEvent>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateAccountAsync_WithExistingCpf_ShouldThrowException()
    {
        // Arrange
        var request = new CreateAccountRequest("John Doe", "12345678909");
        var existingAccount = Account.Create("Existe Usuario", "12345678909");

        _mockRepository.Setup(r => r.GetByCpfAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingAccount);

        // Act
        Func<Task> act = async () => await _service.CreateAccountAsync(request);

        // Assert
        await act.Should().ThrowAsync<ApplicationException>()
            .WithMessage($"CPF {request.Cpf} já está cadastrado");
    }

    [Fact]
    public async Task GetAccountByIdAsync_WithExistingId_ShouldReturnAccount()
    {
        // Arrange
        var account = Account.Create("John Doe", "12345678909");
        var accountId = account.Id;

        _mockRepository.Setup(r => r.GetByIdAsync(accountId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(account);

        // Act
        var result = await _service.GetAccountByIdAsync(accountId);

        // Assert
        result.Should().NotBeNull();
        result?.Id.Should().Be(accountId);
        result?.FullName.Should().Be(account.FullName);
    }

    [Fact]
    public async Task GetAccountByIdAsync_WithNonExistingId_ShouldReturnNull()
    {
        // Arrange
        var accountId = Guid.NewGuid();

        _mockRepository.Setup(r => r.GetByIdAsync(accountId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Account?)null);

        // Act
        var result = await _service.GetAccountByIdAsync(accountId);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task DeactivateAccountAsync_WithActiveAccount_ShouldDeactivate()
    {
        // Arrange
        var account = Account.Create("John Doe", "12345678909");
        account.ClearDomainEvents();

        _mockRepository.Setup(r => r.GetByIdAsync(account.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(account);

        _mockRepository.Setup(r => r.UpdateAsync(It.IsAny<Account>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        await _service.DeactivateAccountAsync(account.Id);

        // Assert
        account.Status.Should().Be(AccountStatus.Inactive);
        _mockRepository.Verify(r => r.UpdateAsync(account, It.IsAny<CancellationToken>()), Times.Once);

        _mockEventPublisher.Verify(e => e.PublishAsync(
                It.IsAny<IDomainEvent>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task DeactivateAccountAsync_WithInactiveAccount_ShouldThrowException()
    {
        // Arrange
        var account = Account.Create("John Doe", "12345678909");
        account.Deactivate();

        _mockRepository.Setup(r => r.GetByIdAsync(account.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(account);

        // Act
        Func<Task> act = async () => await _service.DeactivateAccountAsync(account.Id);

        // Assert
        await act.Should().ThrowAsync<DomainException>()
            .WithMessage("Conta está Inativa");
    }
}