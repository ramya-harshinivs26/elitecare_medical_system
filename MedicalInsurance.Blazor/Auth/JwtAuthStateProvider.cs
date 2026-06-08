using MedicalInsurance.Blazor.Services;
using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;
using System.Text.Json;

namespace MedicalInsurance.Blazor.Auth;
/// <summary>
/// Custom AuthenticationStateProvider for Blazor WebAssembly.
/// Responsible for reading JWT tokens from local storage,
/// extracting claims, validating expiration,
/// and creating the authenticated user context.
/// </summary>
public class JwtAuthStateProvider : AuthenticationStateProvider
{ 
    private const string AuthTokenKey = "authToken";
    private const string AuthenticationType = "jwt";
    private const string NameClaimType = "unique_name";
    private const string RoleClaimType = "role";

    /// <summary>
    /// Service uses to access browser local storage.
    /// </summary>
    private readonly LocalStorageService _localStorage;
    /// <summary>
    /// Represents a anonymous (unauthenticated) user.
    /// </summary>
    private readonly ClaimsPrincipal _anonymous = new(new ClaimsIdentity());

    /// <summary>
    /// Constructor of the jwtauthstateprovider class.
    /// </summary>
    /// <param name="localStorage">
    /// Local storage service used to retrieve JWT tokens.
    /// </param>
    public JwtAuthStateProvider(LocalStorageService localStorage)
    {
        _localStorage = localStorage;
    }

    /// <summary>
    /// Retrieves the current authentication state.
    /// It is called automatically by Blazor whenever it needs
    /// to determine if a user is logged in.
    /// </summary>
    /// <returns>
    /// AuthenticationState containing either:
    /// - Authenticated user
    /// - Anonymous user
    /// </returns>
    public override async Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        try
        {
            //Read token from local storage
            var token = await _localStorage.GetItemAsync(AuthTokenKey);
            
            if (string.IsNullOrWhiteSpace(token))
            {
                return new AuthenticationState(_anonymous);
            }
            //Extract claims from JWT
            var claims = ParseClaimsFromJwt(token).ToList();
            
            // Check for token expiration
            var expClaim = claims.FirstOrDefault(c => c.Type == "exp");
            if (expClaim != null && long.TryParse(expClaim.Value, out var exp))
            {
                var expTime = DateTimeOffset.FromUnixTimeSeconds(exp).UtcDateTime;
                if (expTime <= DateTime.UtcNow)
                {
                    await _localStorage.RemoveItemAsync(AuthTokenKey);
                    return new AuthenticationState(_anonymous);
                }
            }
            //Create authenticated identity
            var identity = new ClaimsIdentity(
                claims,
                AuthenticationType,
                NameClaimType,
                RoleClaimType); 
            
            var user = new ClaimsPrincipal(identity);

            return new AuthenticationState(user);
        }
        catch (Exception)
        {
            return new AuthenticationState(_anonymous);
        }
    }
    /// <summary>
    /// Notifies Blazor that a user has successfully logged in.
    /// Updates the authentication state immediately.
    /// </summary>
    /// <param name="token">
    /// JWT token received after login.
    /// </param>
    public void NotifyUserAuthentication(string token)
    {
        var claims = ParseClaimsFromJwt(token).ToList();
        var identity = new ClaimsIdentity(
            claims,
            AuthenticationType,
            NameClaimType,
            RoleClaimType); 
        
        var user = new ClaimsPrincipal(identity);

        var authState = Task.FromResult(new AuthenticationState(user));
        NotifyAuthenticationStateChanged(authState);
    }

    /// <summary>
    /// Notifies Blazor that the user has logged out.
    /// </summary>
    public void NotifyUserLogout()
    {
        var authState = Task.FromResult(new AuthenticationState(_anonymous));
        NotifyAuthenticationStateChanged(authState);
    }

    /// <summary>
    /// Extracts claims from a JWT token payload.
    /// </summary>
    private IEnumerable<Claim> ParseClaimsFromJwt(string jwt)
    {
        var payload = jwt.Split('.')[1];
        var jsonBytes = ParseBase64WithoutPadding(payload);
        var keyValuePairs = JsonSerializer.Deserialize<Dictionary<string, object>>(jsonBytes);
        
        return keyValuePairs?.Select(kvp => new Claim(kvp.Key, kvp.Value?.ToString() ?? "")) ?? Array.Empty<Claim>();
    }

    /// <summary>
    /// Adds required Base64 padding and converts the JWT payload into a byte array.
    /// </summary>
    /// <param name="base64">Base64 encoded JWT Payload.</param>
    /// <returns>Decoded byte array.</returns>
    private byte[] ParseBase64WithoutPadding(string base64)
    {
        switch (base64.Length % 4)
        {
            case 2: base64 += "=="; break;
            case 3: base64 += "="; break;
        }
        return Convert.FromBase64String(base64);
    }
}
