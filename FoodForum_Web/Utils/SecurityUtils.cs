using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace FoodForum_Web.Utils
{
    public class SecurityUtils
    {
        public static byte[] GenerateSalt(string storedSalt)
        {
            return Encoding.UTF8.GetBytes(storedSalt);
        }

        public static string Hash(string hashStr, string storedSalt)
        {
            try
            {
                byte[] salt = GenerateSalt(storedSalt);
                byte[] hashBytes = GenerateSalt(hashStr);
                // Combine the password and salt, then hash
                byte[] combined = Encoding.UTF8.GetBytes(Convert.ToBase64String(hashBytes) + Convert.ToBase64String(salt));
                // Convert the hashed bytes to a base64 string
                return Convert.ToBase64String(combined);
            }
            catch (Exception ex)
            {
                return "";
            }
        }

        public static string CreateToken(Claim[] claims,string secretKey, DateTime expireTime)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(secretKey);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = expireTime,
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        public static JwtSecurityToken ValidateToken(string token, string secretKey)
        {
            try
            {
                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.UTF8.GetBytes(secretKey);
                tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidateIssuer = false,
                    ValidateAudience = false,
                    ClockSkew = TimeSpan.Zero
                }, out SecurityToken validatedToken);

                return (JwtSecurityToken)validatedToken;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
