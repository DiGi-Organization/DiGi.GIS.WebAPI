using System.Threading;
using System.Threading.Tasks;

namespace DiGi.GIS.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Resolves the caller of a route that accepts both credentials of a user: the one-hour session token (<see cref="SessionUserEmailAsync"/>) and, when the session token does not resolve, a personal access token issued for <paramref name="scope"/>.
        /// <para>Only a route that calls this method accepts a personal access token; every other route keeps <see cref="SessionUserEmailAsync"/> and refuses one. Denies by default: a host without the user extension passes a null <paramref name="accessTokenValidator"/>, and an unknown, revoked, expired or other-scope token resolves to null, which the caller maps to 401.</para>
        /// </summary>
        /// <param name="securityKeyManager">The user extension&apos;s security key manager; <c>null</c> on a GIS-only host.</param>
        /// <param name="tokenRevocationStore">The user extension&apos;s token revocation store; <c>null</c> on a GIS-only host.</param>
        /// <param name="sessionValidityStore">The user extension&apos;s session store, asked about the session token only - a personal access token is not a session; <c>null</c> on a GIS-only host.</param>
        /// <param name="accessTokenValidator">The user extension&apos;s personal access token validator; <c>null</c> on a GIS-only host.</param>
        /// <param name="authorizationHeader">The value of the request&apos;s <c>Authorization</c> header, or <c>null</c>.</param>
        /// <param name="scope">The scope the route requires of a personal access token, one of <see cref="DiGi.WebAPI.Constants.AccessTokenScope"/>.</param>
        /// <param name="cancellationToken">The token that cancels the lookup.</param>
        /// <returns>The caller&apos;s email, or <c>null</c> on every denial path.</returns>
        /// <exception cref="Classes.SessionValidityUnavailableException">When a session token cannot be judged because the value could not be read; answered with 503.</exception>
        public static async Task<string?> UserEmailAsync(DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager, DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore, DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore, DiGi.WebAPI.Interfaces.IAccessTokenValidator? accessTokenValidator, string? authorizationHeader, string scope, CancellationToken cancellationToken = default)
        {
            string? email = await SessionUserEmailAsync(securityKeyManager, tokenRevocationStore, sessionValidityStore, authorizationHeader, cancellationToken);
            if (email is not null || accessTokenValidator is null)
            {
                return email;
            }

            return await accessTokenValidator.EmailAsync(authorizationHeader, scope, cancellationToken);
        }
    }
}
