using AutoMapper;
using KRT.Bank.Application.DTOs;
using KRT.Bank.Application.Interfaces;
using KRT.Bank.Domain.Entities;
using KRT.Bank.Domain.ValueObjects;


namespace KRT.Bank.Application.Services
{
    public interface IAccountService
    {
        Task<AccountResponse> CreateAccountAsync(CreateAccountRequest request, CancellationToken cancellationToken = default);
        Task<AccountResponse?> GetAccountByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<AccountResponse?> GetAccountByCpfAsync(string cpf, CancellationToken cancellationToken = default);
        Task<IEnumerable<AccountResponse>> GetAllAccountsAsync(CancellationToken cancellationToken = default);
        Task<AccountResponse> UpdateAccountAsync(Guid id, UpdateAccountRequest request, CancellationToken cancellationToken = default);
        Task DeleteAccountAsync(Guid id, CancellationToken cancellationToken = default);
        Task DeactivateAccountAsync(Guid id, CancellationToken cancellationToken = default);
        Task ActivateAccountAsync(Guid id, CancellationToken cancellationToken = default);
    }

    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _accountRepository;
        private readonly IEventPublisher _eventPublisher;
        private readonly IMapper _mapper;

        public AccountService(
            IAccountRepository accountRepository,
            IEventPublisher eventPublisher,
            IMapper mapper)
        {
            _accountRepository = accountRepository;
            _eventPublisher = eventPublisher;
            _mapper = mapper;
        }

        public async Task<AccountResponse> CreateAccountAsync(CreateAccountRequest request, CancellationToken cancellationToken = default)
        {
            var cpfLimpo = Cpf.CleanCpf(request.Cpf);

            if (!Cpf.IsValidCpf(cpfLimpo))
                throw new ApplicationException("CPF inválido");

            var existingAccount = await _accountRepository.GetByCpfAsync(cpfLimpo, cancellationToken);
            if (existingAccount != null)
                throw new ApplicationException($"CPF {request.Cpf} já está cadastrado");

            var account = Account.Create(request.FullName, cpfLimpo);

            await _accountRepository.AddAsync(account, cancellationToken);

            foreach (var domainEvent in account.DomainEvents)
            {
                await _eventPublisher.PublishAsync(domainEvent, cancellationToken);
            }

            account.ClearDomainEvents();

            var response = _mapper.Map<AccountResponse>(account);

            return response;
        }

        public async Task<AccountResponse?> GetAccountByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var account = await _accountRepository.GetByIdAsync(id, cancellationToken);
            return account == null ? null : _mapper.Map<AccountResponse>(account);
        }

        public async Task<AccountResponse?> GetAccountByCpfAsync(string cpf, CancellationToken cancellationToken = default)
        {
            var cpfLimpo = Cpf.CleanCpf(cpf);

            if (!Cpf.IsValidCpf(cpfLimpo))
                throw new ApplicationException("CPF inválido");

            var account = await _accountRepository.GetByCpfAsync(cpfLimpo, cancellationToken);
            return account == null ? null : _mapper.Map<AccountResponse>(account);
        }

        public async Task<IEnumerable<AccountResponse>> GetAllAccountsAsync(CancellationToken cancellationToken = default)
        {
            var accounts = await _accountRepository.GetAllAsync(cancellationToken);
            return _mapper.Map<IEnumerable<AccountResponse>>(accounts);
        }

        public async Task<AccountResponse> UpdateAccountAsync(Guid id, UpdateAccountRequest request, CancellationToken cancellationToken = default)
        {
            var account = await _accountRepository.GetByIdAsync(id, cancellationToken);
            if (account == null)
                throw new ApplicationException("Conta não encontrada");

            account.Update(request.FullName, request.Status);
            await _accountRepository.UpdateAsync(account, cancellationToken);

            foreach (var domainEvent in account.DomainEvents)
            {
                await _eventPublisher.PublishAsync(domainEvent, cancellationToken);
            }
            account.ClearDomainEvents();

            return _mapper.Map<AccountResponse>(account);
        }

        public async Task DeleteAccountAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var account = await _accountRepository.GetByIdAsync(id, cancellationToken);
            if (account == null)
                throw new ApplicationException("Conta não encontrada");

            await _accountRepository.DeleteAsync(account, cancellationToken);
        }

        public async Task DeactivateAccountAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var account = await _accountRepository.GetByIdAsync(id, cancellationToken);
            if (account == null)
                throw new ApplicationException("Conta não encontrada");

            account.Deactivate();
            await _accountRepository.UpdateAsync(account, cancellationToken);

            foreach (var domainEvent in account.DomainEvents)
            {
                await _eventPublisher.PublishAsync(domainEvent, cancellationToken);
            }
            account.ClearDomainEvents();
        }

        public async Task ActivateAccountAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var account = await _accountRepository.GetByIdAsync(id, cancellationToken);
            if (account == null)
                throw new ApplicationException("Conta não encontrada");

            account.Activate();
            await _accountRepository.UpdateAsync(account, cancellationToken);

            foreach (var domainEvent in account.DomainEvents)
            {
                await _eventPublisher.PublishAsync(domainEvent, cancellationToken);
            }
            account.ClearDomainEvents();
        }
    }
}
