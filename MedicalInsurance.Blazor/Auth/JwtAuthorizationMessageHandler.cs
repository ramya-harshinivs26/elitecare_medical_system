using MedicalInsurance.Blazor.Services;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace MedicalInsurance.Blazor.Auth
{
    /// <summary>
    /// HTTP message handler that automatically attaches the
    /// JWT bearer token stored in browser local storage
    /// to all outgoing API requests.
    ///
    /// This ensures authenticated API access without
    /// manually adding authorization headers in every service call.
    /// </summary>
    public class JwtAuthorizationMessageHandler : DelegatingHandler
    {
        /// <summary>
        /// Service used to access browser local storage.
        /// </summary>
        private readonly LocalStorageService _localStorage;

        public JwtAuthorizationMessageHandler(LocalStorageService localStorage)
        {
            _localStorage = localStorage;
        }

        /// <summary>
        /// Intercepts outgoing HTTP requests and adds the
        /// Authorization header containing the JWT bearer token
        /// if one exists in local storage.
        /// </summary>
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var token = await _localStorage.GetItemAsync("authToken");
            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            return await base.SendAsync(request, cancellationToken);
        }
    }
}
