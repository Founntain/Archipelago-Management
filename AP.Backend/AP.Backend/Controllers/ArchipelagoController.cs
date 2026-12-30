using System.Formats.Asn1;
using AP.Backend.Api.Tetrio;
using AP.Backend.Database;
using AP.Backend.Database.Entities;
using AP.Backend.Requests;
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
            InterestCheckStart = new DateTimeOffset(x.InterestCheckStart, TimeSpan.Zero),
            InterestCheckEnd = new DateTimeOffset(x.InterestCheckEnd, TimeSpan.Zero),
            StartDate = new DateTimeOffset(x.StartDate, TimeSpan.Zero),
            x.IsStarted,
            x.IsFinished,
            Participants = x.Participants.Select(y => new
            {
                y.Id,
                y.User.Username,
                y.User.DiscordId,
                y.User.AvatarHash,
                y.User.IsTetrioSupporter,
                IsTetrioStaff = y.User.IsTetrioStaff(),
                y.Games
            })
        }).FirstOrDefaultAsync();

        return Ok(ap);
    }

    [HttpPost]
    [Route("{archipelagoId}/updateParticipant")]
    public async Task<ActionResult> UpdateParticipant(Guid archipelagoId, [FromBody] ParticipantUpdateRequest request)
    {
        return Ok();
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

        var isSupporterOrStaff = user.IsTetrioSupporter || user.IsTetrioStaff();

        // Only accept new participants, if interest check is active. If not, give ability to leave
        if (archipelago.InterestCheckStart < date && archipelago.InterestCheckEnd >= date || archipelago.Participants.Any(x => x.Id == user.Id))
        {
            var participant = archipelago.Participants.FirstOrDefault(x => x.UserID == user.Id);

            if (participant != null)
            {
                if (!isSupporterOrStaff)
                {
                    archipelago.Participants.Remove(participant);
                    await _context.SaveChangesAsync();

                    return StatusCode(StatusCodes.Status403Forbidden, "You were removed from the Archipelago, because your Supporter status has expired");
                }

                _context.Participants.Remove(participant);
                await _context.SaveChangesAsync();

                return Ok("Your interest has been removed");
            }
            else
            {
                if (!isSupporterOrStaff)
                {
                    return StatusCode(StatusCodes.Status403Forbidden, "You don't have TETR.IO Supporter which is required for this Archipelago");
                }

                participant = new Participant()
                {
                    UserID = user.Id,
                    ArchipelagoID = archipelagoId,
                };

                await _context.Participants.AddAsync(participant);

                await _context.SaveChangesAsync();

                return Ok("Your interest has been noted");
            }
        }

        if (archipelago.InterestCheckStart < date && archipelago.InterestCheckEnd < date || archipelago.Participants.Any(x => x.Id == user.Id))
        {
            var participant = archipelago.Participants.FirstOrDefault(x => x.UserID == user.Id);

            if (participant != null)
            {
                _context.Participants.Remove(participant);
                await _context.SaveChangesAsync();

                return Ok("Your interest has been removed");
            }

            return Ok();
        }

        return BadRequest("The Archipelago is not currently accepting new participants, as interest check has ended");
    }

    [HttpPost]
    [Route("{archipelagoId}/password")]
    public async Task<ActionResult> GetArchipelagoPassword(Guid archipelagoId)
    {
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

        if (archipelago == null) return Ok($"Archipelago with ID {archipelagoId} does not exist or is not started yet");

        var isSupporterOrStaff = user.IsTetrioSupporter || user.IsTetrioStaff();

        if (!isSupporterOrStaff)
        {
            var participant = archipelago.Participants.FirstOrDefault(x => x.UserID == user.Id);

            if (participant != null)
            {
                archipelago.Participants.Remove(participant);
                await _context.SaveChangesAsync();

                return StatusCode(StatusCodes.Status403Forbidden, "You were removed from the Archipelago, because your Supporter status has expired");
            }
        }

        if (archipelago.Participants.Any(x => x.UserID == user.Id))
        {
            return Ok(archipelago.Password);
        }
        else
        {
            return Unauthorized();
        }
    }

    [HttpPost]
    [Route("updateAllSupporterStatus")]
    public async Task<ActionResult> UpdateAllSupporterStatus()
    {
        var authResult = await CheckIfAuthorized(_context);

        if (!authResult.IsAuthorized)
        {
            ResetCookies();

            return StatusCode(authResult.StatusCode, $"{authResult.StatusCode} - Unauthorized. Reason: {authResult.ResponseText}");
        }

        var user = authResult.User;

        if (user == null) return NotFound("User not found. Are you logged in?");
        if(!user.IsAdmin) return StatusCode(StatusCodes.Status403Forbidden, "You are not authorized to perform this action");

        var usersToUpdate = await _context.Users.AsNoTracking().ToListAsync();

        foreach (var u in usersToUpdate)
        {
            Console.WriteLine($"Updating user {u.Id} - {u.Username}");

            var userInContext = await _context.Users.FirstOrDefaultAsync(x => x.Id == u.Id);

            if(userInContext == null) continue;

            var tetrioResult = await _tetrioApi.GetUserInformation(userInContext.Username);

            if(tetrioResult == null) continue;

            userInContext.TetrioRole = tetrioResult.Role;
            userInContext.IsTetrioSupporter = tetrioResult.Supporter;

            Console.WriteLine($"\tUpdated successful");
        }

        var x = await _context.SaveChangesAsync();

        Console.WriteLine($"Supporter status updated for {x} users");

        return Ok($"Supporter status updated for {x} users");
    }
}