using DiGi.WebAPI.Classes;
using DiGi.WebAPI.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.GIS.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Names who makes a request, for counting only: it opens nothing.
        /// </summary>
        /// <param name="httpContext">The request.</param>
        /// <param name="clientAddressOptions">Whose word about the address of a caller is taken.</param>
        /// <param name="cancellationToken">A token to cancel the look-up.</param>
        /// <returns>The e-mail of the signed-in account or of the owner of the personal access token; <c>key</c> and the address of the caller for a request that carries an access key, which is not verified here; otherwise <c>anonymous</c> and the address.</returns>
        public static async Task<string> CallerAsync(this HttpContext? httpContext, ClientAddressOptions? clientAddressOptions, CancellationToken cancellationToken = default)
        {
            if (httpContext is null)
            {
                return "anonymous";
            }

            string? address = DiGi.WebAPI.Query.ClientAddress(httpContext, clientAddressOptions);

            // The key is not verified here, so the address stays in the name.
            if (httpContext.Request.Headers.ContainsKey(Constants.Header.Key))
            {
                return $"key {address}";
            }

            string? authorizationHeader = httpContext.Request.Headers.Authorization;
            if (!string.IsNullOrWhiteSpace(authorizationHeader))
            {
                IServiceProvider? serviceProvider = httpContext.RequestServices;

                string? email = await SessionUserEmailAsync(serviceProvider?.GetService<SecurityKeyManager>(), serviceProvider?.GetService<TokenRevocationStore>(), serviceProvider?.GetService<SessionValidityStore>(), authorizationHeader, cancellationToken);
                if (email is null && serviceProvider?.GetService<IAccessTokenValidator>() is IAccessTokenValidator accessTokenValidator)
                {
                    AccessTokenIdentity? accessTokenIdentity = await accessTokenValidator.IdentityAsync(authorizationHeader, [DiGi.WebAPI.Constants.AccessTokenScope.OrtoAreaRead, DiGi.WebAPI.Constants.AccessTokenScope.NodeRead, DiGi.WebAPI.Constants.AccessTokenScope.NodeRun], cancellationToken);
                    email = accessTokenIdentity?.Email;
                }

                if (email is not null)
                {
                    return email;
                }
            }

            return $"anonymous {address}";
        }
    }
}
