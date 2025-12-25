using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;

namespace LMS_VENDOR_MASTER.Controllers.Portal
{
    [ApiController]
    [Route("api/[controller]")]
    public class CryptoController : ControllerBase
    {
        private readonly CryptoHelper _cryptoHelper;

        // Inject IConfiguration and initialize CryptoHelper
        public CryptoController(IConfiguration configuration)
        {
            _cryptoHelper = new CryptoHelper(configuration);
        }
        [HttpPost("encrypt-decrypt")]
        public IActionResult Test([FromBody] CryptoRequest request)
        {
            var data = new Dictionary<string, string>
    {
        { "EmailId", request.EmailId ?? string.Empty },
        { "Password", request.Password ?? string.Empty },
    };

            var encrypted = _cryptoHelper.EncryptMultiple(data);
            var decrypted = _cryptoHelper.DecryptMultiple(encrypted);

            return Ok(new
            {
                Original = data,
                Encrypted = encrypted,
                Decrypted = decrypted
            });
        }
    }
}
