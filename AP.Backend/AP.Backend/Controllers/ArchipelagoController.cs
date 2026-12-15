using System.Formats.Asn1;
using AP.Backend.Api.Tetrio;
using AP.Backend.Database;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AP.Backend.Controllers;

public class ArchipelagoController : BaseController
{
    private readonly TetrioApi _tetrioApi;

    public ArchipelagoController(ArchipelagoContext context, TetrioApi tetrioApi) : base(context)
    {
        _tetrioApi = tetrioApi;
    }

    [HttpGet]
    public async Task<IActionResult> GetArchipelago()
    {
        var date = DateTime.UtcNow;

        var ap = await _context.Archipelagoes.AsNoTracking().Where(x => (x.InterestCheckStart <= date && x.InterestCheckEnd >= date) || (x.InterestCheckEnd <= date && x.StartDate >= date)).Select(x => new
        {
            x.Id,
            x.Name,
            x.Description,
            x.InterestCheckStart,
            x.InterestCheckEnd,
            x.StartDate,
            x.IsStarted,
            x.IsFinished,
            Participants = x.Participants.Select(y => new
            {
                y.Id,
                y.Username,
                y.DiscordId,
                y.AvatarHash,
                y.IsTetrioSupporter
            })
        }).FirstOrDefaultAsync();

        return Ok(ap);
    }

    [HttpPost]
    [Route("{archipelagoId}/signup")]
    public async Task<ActionResult> ToggleSignUpStatus(Guid archipelagoId)
    {
        var date = DateTime.UtcNow;

        var authResult = await CheckIfAuthorized(_context);

        if (!authResult.IsAuthorized)
        {
            ResetCookies();

            return StatusCode(authResult.StatusCode, $"{authResult.StatusCode} - Unauthorized. Reason: {authResult.ResponseText}");
        }

        var user = authResult.User;

        if (user == null) return NotFound("User not found. Are you logged in?");

        var tetrioUser = await _tetrioApi.GetUserInformation(user.Username);

        if (tetrioUser == null) return NotFound("Could not update TETR.IO user information. User was not found");

        user.IsTetrioSupporter = tetrioUser.Supporter;

        await _context.SaveChangesAsync();

        var archipelago = await _context.Archipelagoes.Include(x => x.Participants).FirstOrDefaultAsync(x => x.Id.Equals(archipelagoId));

        if (archipelago == null) return NotFound($"Archipelago with ID {archipelagoId} not found");

        // Only accept new participants, if interest check is active. If not, give ability to leave
        if (archipelago.InterestCheckStart <= date && archipelago.InterestCheckEnd >= date || archipelago.Participants.Any(x => x.Id == user.Id))
        {
            if (!user.IsTetrioSupporter)
            {
                archipelago.Participants.Remove(user);
                await _context.SaveChangesAsync();

                return Forbid("You were removed from the Archipelago, because your Supporter status has expired");
            }

            if (archipelago.Participants.Any(x => x.Id == user.Id))
                archipelago.Participants.Remove(user);
            else
                archipelago.Participants.Add(user);

            await _context.SaveChangesAsync();

            return Ok("You status has been successfully updated");

        }

        return BadRequest("The Archipelago is not currently accepting new participants, as interest check has ended");
    }

    [HttpPost]
    [Route("{archipelagoId}/password")]
    public async Task<ActionResult> GetArchipelagoPassword(Guid archipelagoId)
    {
        var date = DateTime.UtcNow;

        var authResult = await CheckIfAuthorized(_context);

        if (!authResult.IsAuthorized)
        {
            ResetCookies();

            return StatusCode(authResult.StatusCode, $"{authResult.StatusCode} - Unauthorized. Reason: {authResult.ResponseText}");
        }

        var user = authResult.User;

        if (user == null) return NotFound("User not found. Are you logged in?");

        var tetrioUser = await _tetrioApi.GetUserInformation(user.Username);

        if (tetrioUser == null) return NotFound("Could not update TETR.IO user information. User was not found");

        user.IsTetrioSupporter = tetrioUser.Supporter;

        await _context.SaveChangesAsync();

        var archipelago = await _context.Archipelagoes.Include(x => x.Participants).FirstOrDefaultAsync(x => x.Id.Equals(archipelagoId) && x.IsStarted);

        if (archipelago == null) return NotFound($"Archipelago with ID {archipelagoId} not found");

        if (!user.IsTetrioSupporter)
        {
            archipelago.Participants.Remove(user);
            await _context.SaveChangesAsync();

            return Forbid("You were removed from the Archipelago, because your Supporter status has expired");
        }

        if (archipelago.Participants.Any(x => x.Id == user.Id))
        {
            return Ok(archipelago.Password);
        }
        else
        {
            return Unauthorized();
        }
    }
}