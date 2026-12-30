using AP.Backend.Api.Discord;
using AP.Backend.Api.Tetrio;
using AP.Backend.Database;
using AP.Backend.Database.Entities;
using AP.Backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AP.Backend.Controllers;

public class AuthController : BaseController
{
    private readonly EncryptionService _encryptionService;
    private readonly DiscordApi _discordApi;
    private readonly TetrioApi _tetrioApi;

    private readonly string _discordClientSecret;

    public AuthController(TetrioApi tetrioApi, DiscordApi discordApi, EncryptionService encryptionService, ArchipelagoContext context) : base(context)
    {
        _discordApi = discordApi;
        _tetrioApi =  tetrioApi;
        _encryptionService = encryptionService;

        if (System.IO.File.Exists("/run/secrets/AP_DISCORD_CLIENT_SECRET"))
        {
            _discordClientSecret = System.IO.File.ReadAllText("/run/secrets/AP_DISCORD_CLIENT_SECRET");

            Console.WriteLine($"loaded discord-client-secrets from secrets");

            return;
        }

        var discordClientSecret = Environment.GetEnvironmentVariable("AP_DISCORD_CLIENT_SECRET");

        if (string.IsNullOrEmpty(discordClientSecret))
        {
            throw new ArgumentException("AP_DISCORD_CLIENT_SECRET environment variable is not set.");
        }

        _discordClientSecret = discordClientSecret;

        Console.WriteLine("loaded AP_DISCORD_CLIENT_SECRET from environment variable");
    }

    [HttpGet]
    [Route("discord")]
    public async Task<ActionResult> DiscordAuth([FromQuery] string code, [FromQuery] string? state)
    {
        if (string.IsNullOrEmpty(code))
        {
            return BadRequest("Authorization code is missing.");
        }

        if (string.IsNullOrEmpty(state))
        {
            return BadRequest("Missing code or state parameter.");
        }

        try
        {
            // Exchange the code for an access token
            var values = new Dictionary<string, string>
            {
                { "client_id", "1582413174076870748" },
                { "client_secret", _discordClientSecret },
                { "grant_type", "authorization_code"  },
                { "code", code },
                #if DEBUG
                { "redirect_uri", "https://localhost:7181/auth/discord" }
                #else
                { "redirect_uri", "https://ap.founntain.dev/auth/discord" }
                #endif
            };

            using var client = new HttpClient();

            var tokenResult = await _discordApi.GetDiscordToken(values);

            if (!string.IsNullOrEmpty(tokenResult.ErrorMessage))
            {
                return BadRequest(tokenResult.ErrorMessage);
            }

            var discordUser = await _discordApi.GetDiscordUser(tokenResult.AccessToken);

            if (!string.IsNullOrEmpty(discordUser.ErrorMessage))
            {
                return BadRequest(discordUser.ErrorMessage);
            }

            var tetrioUserResult = await _tetrioApi.GetUserFromDiscordId(discordUser.Id);

            var tetrioUser = tetrioUserResult?.Users.FirstOrDefault();

            if (tetrioUser == null)
            {
                return StatusCode(404, "User not found. This could also mean, that your discord account is not linked to a TETR.IO account or is not publicly visible.");
            }

            var detailedTetrioUser = await _tetrioApi.GetUserInformation(tetrioUser.Id);

            if (detailedTetrioUser == null)
            {
                return StatusCode(404, "User not found. This could also mean, that your discord account is not linked to a TETR.IO account or is not publicly visible.");
            }

            // Check if we got a user already for the given TETR.IO User that we loaded with the discord ID;
            var dbUser = await _context.Users.FirstOrDefaultAsync(x => x.TetrioId == tetrioUser.Id);

            if (dbUser == null)
            {
                dbUser = new User()
                {
                    TetrioId = detailedTetrioUser.Id,
                    TetrioRole = detailedTetrioUser.Role,
                    Username = detailedTetrioUser.Username,

                    IsTetrioSupporter = detailedTetrioUser.Supporter,
                    SessionToken = Guid.NewGuid(),

                    DiscordId = discordUser.Id,
                    AvatarHash = discordUser.Avatar,
                    AccessToken = _encryptionService.EncryptWithIv(tokenResult.AccessToken),
                    RefreshToken = _encryptionService.EncryptWithIv(tokenResult.RefreshToken),
                    ExpiresAt = DateTimeOffset.UtcNow.AddSeconds(tokenResult.ExpiresIn),
                };

                await _context.AddAsync(dbUser);
                await _context.SaveChangesAsync();
            }
            else
            {
                if(tetrioUser.Username != dbUser.Username)
                    dbUser.Username = detailedTetrioUser.Username;

                dbUser.IsTetrioSupporter = detailedTetrioUser.Supporter;
                dbUser.TetrioRole = detailedTetrioUser.Role;
                dbUser.AvatarHash = discordUser.Avatar;

                if (dbUser.DiscordId != discordUser.Id)
                    dbUser.DiscordId = discordUser.Id;

                dbUser.SessionToken = Guid.NewGuid();
                dbUser.AccessToken = _encryptionService.EncryptWithIv(tokenResult.AccessToken);
                dbUser.RefreshToken = _encryptionService.EncryptWithIv(tokenResult.RefreshToken);
                dbUser.ExpiresAt = DateTimeOffset.UtcNow.AddSeconds(tokenResult.ExpiresIn);

                await _context.SaveChangesAsync();
            }

#if DEBUG
            HttpContext.Response.Cookies.Append("username", dbUser.Username, new CookieOptions
            {
                Path = "/",
                HttpOnly = false,
                Secure = false,
                SameSite = SameSiteMode.Strict,
                Expires = dbUser.ExpiresAt,
            });

            HttpContext.Response.Cookies.Append("session_token", dbUser.SessionToken.ToString(), new CookieOptions
            {
                Path = "/",
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = dbUser.ExpiresAt,
            });
#else
            HttpContext.Response.Cookies.Append("username", dbUser.Username.ToString(), new CookieOptions
            {
                Path = "/",
                HttpOnly = false,
                Secure = true,
                SameSite = SameSiteMode.None,
                Domain = ".founntain.dev",
                Expires = dbUser.ExpiresAt,
            });

            HttpContext.Response.Cookies.Append("session_token", dbUser.SessionToken.ToString(), new CookieOptions
            {
                Path = "/",
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Domain = ".founntain.dev",
                Expires = dbUser.ExpiresAt,
            });
#endif

            return Redirect(Uri.UnescapeDataString(state));
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"An error occurred: {ex.Message}");
        }
    }

    [HttpPost]
    [Route("")]
    public async Task<ActionResult> GetProfileFromAuthorization()
    {
        var authResult = await CheckIfAuthorized(_context);

        if (!authResult.IsAuthorized)
        {
            ResetCookies();

            return StatusCode(authResult.StatusCode, $"{authResult.StatusCode} - Unauthorized. Reason: {authResult.ResponseText}");
        }

        var user = authResult.User;

        if (user == null) return Ok("You are not authorized to submit daily challenges, please log in again and try again");

        var userInfo = await _tetrioApi.GetUserInformation(user.TetrioId);

        if(userInfo == default) return NotFound("Userinfo could not be fetched from TETR.IO API");

        user.TetrioRole = userInfo.Role;
        user.IsTetrioSupporter = userInfo.Supporter;

        if(userInfo.Username != user.Username)
        {
            user.Username = userInfo.Username;
        }

        await _context.SaveChangesAsync();

        return Ok(new UserInfo
        {
            Username = user.Username,
            DiscordId = user.DiscordId,
            AvatarHash = user.AvatarHash,
            IsSupporter = user.IsTetrioSupporter,
            IsTetrioStaff = user.IsTetrioStaff(),
            IsAdmin = user.IsAdmin
        });
    }

    [HttpPost]
    [Route("logout")]
    public async Task<ActionResult> Logout()
    {
        var authResult = await CheckIfAuthorized(_context);

        if (!authResult.IsAuthorized)
        {
            ResetCookies();

            return StatusCode(authResult.StatusCode, $"{authResult.StatusCode} - Unauthorized. Reason: {authResult.ResponseText}");
        }

        var user = authResult.User;

        if (user == null)
        {
            ResetCookies();

            return Ok("You are not authorized or user not found");
        }

        user.SessionToken = null;
        user.AccessToken = null;
        user.RefreshToken = null;
        user.ExpiresAt = null;

        await _context.SaveChangesAsync();

        return Ok("Logged out successfully");
    }
}