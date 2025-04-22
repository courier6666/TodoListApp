namespace TodoListApp.WebApp.Options
{
    /// <summary>
    /// Represents the settings for JWT (JSON Web Token) authentication.
    /// </summary>
    public class JwtSettings
    {
        /// <summary>
        /// Gets or sets a value indicating whether the issuer signing key should be validated.
        /// </summary>
        public bool ValidateIssuerSigningKey { get; set; }

        /// <summary>
        /// Gets or sets the issuer signing key used to validate the token's signature.
        /// </summary>
        public string IssuerSigningKey { get; set; } = default!;

        /// <summary>
        /// Gets or sets a value indicating whether the issuer should be validated.
        /// Default is true.
        /// </summary>
        public bool ValidateIssuer { get; set; } = true;

        /// <summary>
        /// Gets or sets the valid issuer for the token.
        /// </summary>
        public string ValidIssuer { get; set; } = default!;

        /// <summary>
        /// Gets or sets a value indicating whether the audience should be validated.
        /// Default is true.
        /// </summary>
        public bool ValidateAudience { get; set; } = true;

        /// <summary>
        /// Gets or sets the valid audience for the token.
        /// </summary>
        public string ValidAudience { get; set; } = default!;

        /// <summary>
        /// Gets or sets a value indicating whether the expiration time of the token is required.
        /// </summary>
        public bool RequireExpirationTime { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the token lifetime should be validated.
        /// Default is true.
        /// </summary>
        public bool ValidateLifetime { get; set; } = true;
    }
}
