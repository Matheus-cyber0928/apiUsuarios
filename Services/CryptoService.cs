using BCrypt.Net;

namespace apiUsuarios.Services
{
    public class CryptoService
    {
        //Gerar um Hash seguro para a senha fornecida 
        public static string EncryptPassword(string password)
        {

            return BCrypt.Net.BCrypt.HashPassword(password);
        }
        // Verificar se a senha fornecida corresponde ao hash armazenamento
        public static bool VerifyPassword(string password, string hashPassword)
        {

            return BCrypt.Net.BCrypt.Verify(password, hashPassword);
        }
    }
}
