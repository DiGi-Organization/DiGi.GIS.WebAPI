using System;

namespace DiGi.GIS.WebAPI.Classes
{
    /// <summary>
    /// The sessions of an account could not be judged, because <c>users.sessions_valid_from</c> could not be read (DiGi-Organization/DiGi.GIS.WebAPI#113).
    /// <para>It is not a denial: the web pages take a 401 as a spent session and sign the user out, so <see cref="TransientDatabaseFailureAttribute"/> answers it with 503 and <c>Retry-After</c>.</para>
    /// </summary>
    public sealed class SessionValidityUnavailableException : Exception
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="SessionValidityUnavailableException"/> class.
        /// </summary>
        public SessionValidityUnavailableException()
            : base("The time from which the sessions of an account are valid could not be read.")
        {
        }
    }
}
