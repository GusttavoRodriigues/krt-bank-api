using KRT.Bank.Application.DTOs;
using KRT.Bank.Application.Interfaces;
using KRT.Bank.Domain.Entities;
using KRT.Bank.Domain.ValueObjects;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace KRT.Bank.Infrastructure.Repositories;

public class CachedAccountRepository : IAccountRepository
{
    private readonly IAccountRepository _innerRepository;
    private readonly IMemoryCache? _memoryCache;
    private readonly IDistributedCache? _distributedCache;
    private readonly ILogger<CachedAccountRepository> _logger;
    private readonly bool _useDistributedCache;

    private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = false
    };

    public CachedAccountRepository(
        IAccountRepository innerRepository,
        IMemoryCache memoryCache,
        ILogger<CachedAccountRepository> logger)
    {
        _innerRepository = innerRepository;
        _memoryCache = memoryCache;
        _logger = logger;
        _useDistributedCache = false;
    }

    public CachedAccountRepository(
        IAccountRepository innerRepository,
        IDistributedCache distributedCache,
        ILogger<CachedAccountRepository> logger)
    {
        _innerRepository = innerRepository;
        _distributedCache = distributedCache;
        _logger = logger;
        _useDistributedCache = true;
    }

    private async Task<AccountCacheDto?> GetFromCacheAsync(string cacheKey, CancellationToken cancellationToken = default)
    {
        try
        {
            if (_useDistributedCache && _distributedCache != null)
            {
                var cachedData = await _distributedCache.GetStringAsync(cacheKey, cancellationToken);
                if (!string.IsNullOrEmpty(cachedData))
                {
                    _logger.LogDebug("Cache HIT (Redis): {CacheKey}", cacheKey);
                    return JsonSerializer.Deserialize<AccountCacheDto>(cachedData, _jsonOptions);
                }
            }
            else if (_memoryCache != null)
            {
                if (_memoryCache.TryGetValue(cacheKey, out AccountCacheDto? cachedValue))
                {
                    _logger.LogDebug("Cache HIT (Memory): {CacheKey}", cacheKey);
                    return cachedValue;
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Erro ao ler do cache: {CacheKey}", cacheKey);
        }

        _logger.LogDebug("Cache MISS: {CacheKey}", cacheKey);
        return null;
    }

    private async Task SetCacheAsync(string cacheKey, AccountCacheDto value, CancellationToken cancellationToken = default)
    {
        try
        {
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(24)
            };

            if (_useDistributedCache && _distributedCache != null)
            {
                var serialized = JsonSerializer.Serialize(value, _jsonOptions);
                await _distributedCache.SetStringAsync(cacheKey, serialized, options, cancellationToken);
                _logger.LogDebug("Cache SET (Redis): {CacheKey}", cacheKey);
            }
            else if (_memoryCache != null)
            {
                _memoryCache.Set(cacheKey, value, TimeSpan.FromHours(24));
                _logger.LogDebug("Cache SET (Memory): {CacheKey}", cacheKey);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Erro ao salvar no cache: {CacheKey}", cacheKey);
        }
    }

    private async Task RemoveFromCacheAsync(string cacheKey, CancellationToken cancellationToken = default)
    {
        try
        {
            if (_useDistributedCache && _distributedCache != null)
            {
                await _distributedCache.RemoveAsync(cacheKey, cancellationToken);
                _logger.LogDebug("Cache REMOVE (Redis): {CacheKey}", cacheKey);
            }
            else if (_memoryCache != null)
            {
                _memoryCache.Remove(cacheKey);
                _logger.LogDebug("Cache REMOVE (Memory): {CacheKey}", cacheKey);
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Erro ao remover do cache: {CacheKey}", cacheKey);
        }
    }

    public async Task<Account?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var cacheKey = $"account:{id}";

        var cachedDto = await GetFromCacheAsync(cacheKey, cancellationToken);
        if (cachedDto != null &&
            cachedDto.Id != Guid.Empty &&
            !string.IsNullOrEmpty(cachedDto.FullName) &&
            !string.IsNullOrEmpty(cachedDto.Cpf))
        {
            _logger.LogDebug("Retornando conta do cache: {AccountId}", id);
            return cachedDto.ToEntity();
        }

        var account = await _innerRepository.GetByIdAsync(id, cancellationToken);

        if (account != null)
        {
            _logger.LogDebug("Salvando conta no cache: {AccountId}", id);

            var dto = new AccountCacheDto(account);
            await SetCacheAsync(cacheKey, dto, cancellationToken);
        }

        return account;
    }

    public async Task<Account?> GetByCpfAsync(string cpf, CancellationToken cancellationToken = default)
    {
        var cpfLimpo = Cpf.CleanCpf(cpf);
        var cacheKey = $"account:cpf:{cpfLimpo}";

        var cachedDto = await GetFromCacheAsync(cacheKey, cancellationToken);
        if (cachedDto != null)
        {
            _logger.LogDebug("Retornando conta do cache por CPF: {Cpf}", cpfLimpo);
            return cachedDto.ToEntity();
        }

        var account = await _innerRepository.GetByCpfAsync(cpfLimpo, cancellationToken);

        if (account != null)
        {
            _logger.LogDebug("Salvando conta no cache por CPF: {Cpf}", cpfLimpo);

            var dto = new AccountCacheDto(account);
            await SetCacheAsync(cacheKey, dto, cancellationToken);

            await SetCacheAsync($"account:{account.Id}", dto, cancellationToken);
        }

        return account;
    }

    public async Task<IEnumerable<Account>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _innerRepository.GetAllAsync(cancellationToken);
    }

    public async Task AddAsync(Account account, CancellationToken cancellationToken = default)
    {
        await _innerRepository.AddAsync(account, cancellationToken);

        await RemoveFromCacheAsync($"account:{account.Id}", cancellationToken);
        await RemoveFromCacheAsync($"account:cpf:{account.Cpf.Value}", cancellationToken);
    }

    public async Task UpdateAsync(Account account, CancellationToken cancellationToken = default)
    {
        await _innerRepository.UpdateAsync(account, cancellationToken);

        await RemoveFromCacheAsync($"account:{account.Id}", cancellationToken);
        await RemoveFromCacheAsync($"account:cpf:{account.Cpf.Value}", cancellationToken);
    }

    public async Task DeleteAsync(Account account, CancellationToken cancellationToken = default)
    {
        await _innerRepository.DeleteAsync(account, cancellationToken);

        await RemoveFromCacheAsync($"account:{account.Id}", cancellationToken);
        await RemoveFromCacheAsync($"account:cpf:{account.Cpf.Value}", cancellationToken);
    }
}