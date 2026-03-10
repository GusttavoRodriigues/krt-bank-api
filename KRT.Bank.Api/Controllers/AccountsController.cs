using KRT.Bank.Application.DTOs;
using KRT.Bank.Application.Services;
using KRT.Bank.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace KRT.Bank.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountsController : ControllerBase
    {
        private readonly IAccountService _accountService;
        private readonly ILogger<AccountsController> _logger;

        public AccountsController(
            IAccountService accountService,
            ILogger<AccountsController> logger)
        {
            _accountService = accountService;
            _logger = logger;
        }

        [HttpPost]
        [ProducesResponseType(typeof(AccountResponse), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<ActionResult<AccountResponse>> CreateAccount(
            [FromBody] CreateAccountRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                var account = await _accountService.CreateAccountAsync(request, cancellationToken);
                return CreatedAtAction(nameof(GetAccountById), new { id = account.Id }, account);
            }
            catch (ApplicationException ex) when (ex.Message.Contains("já existe"))
            {
                return Conflict(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao criar conta");
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id:guid}")]
        [ProducesResponseType(typeof(AccountResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<AccountResponse>> GetAccountById(
            Guid id,
            CancellationToken cancellationToken)
        {
            var account = await _accountService.GetAccountByIdAsync(id, cancellationToken);

            if (account == null)
                return NotFound("Nenhuma conta encontrada com esse Id");

            return Ok(account);
        }

        [HttpGet("cpf/{cpf}")]
        [ProducesResponseType(typeof(AccountResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<AccountResponse>> GetAccountByCpf(
            string cpf,
            CancellationToken cancellationToken)
        {

            try
            {
                var account = await _accountService.GetAccountByCpfAsync(cpf, cancellationToken);
                if (account == null)
                    return NotFound("Nenhuma conta encontrada com esse cpf");

                return Ok(account);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.Message);
                return BadRequest(ex.Message);
            }              
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<AccountResponse>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<AccountResponse>>> GetAllAccounts(
            CancellationToken cancellationToken)
        {
            var accounts = await _accountService.GetAllAccountsAsync(cancellationToken);
            return Ok(accounts);
        }

        [HttpPut("{id:guid}")]
        [ProducesResponseType(typeof(AccountResponse), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<AccountResponse>> UpdateAccount(
            Guid id,
            [FromBody] UpdateAccountRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                var account = await _accountService.UpdateAccountAsync(id, request, cancellationToken);
                return Ok(account);
            }
            catch (ApplicationException ex) when (ex.Message.Contains("Não encontrado"))
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro ao tentar atualizar a conta {AccountId}", id);
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id:guid}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteAccount(
            Guid id,
            CancellationToken cancellationToken)
        {
            try
            {
                await _accountService.DeleteAccountAsync(id, cancellationToken);
                return NoContent();
            }
            catch (ApplicationException ex) when (ex.Message.Contains("Conta não encontrada"))
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPatch("{id:guid}/deactivate")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> DeactivateAccount(
            Guid id,
            CancellationToken cancellationToken)
        {
            try
            {
                await _accountService.DeactivateAccountAsync(id, cancellationToken);
                return NoContent();
            }
            catch (ApplicationException ex) when (ex.Message.Contains("Conta não encontrada"))
            {
                return NotFound(ex.Message);
            }
            catch (DomainException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPatch("{id:guid}/activate")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> ActivateAccount(
            Guid id,
            CancellationToken cancellationToken)
        {
            try
            {
                await _accountService.ActivateAccountAsync(id, cancellationToken);
                return NoContent();
            }
            catch (ApplicationException ex) when (ex.Message.Contains("Conta não encontrada"))
            {
                return NotFound(ex.Message);
            }
            catch (DomainException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
