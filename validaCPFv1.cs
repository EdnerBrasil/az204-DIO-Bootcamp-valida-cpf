using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace az204_DIO_Bootcamp_valida_cpf
{
    public static class validaCPFv1
    {
        [FunctionName("validaCPFv1")]
        public static async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "cpf/validate")] HttpRequest req,
            ILogger log)
        {
            log.LogInformation("CPF validation request received.");

            string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            CpfValidationRequest data = JsonConvert.DeserializeObject<CpfValidationRequest>(requestBody);
            string cpf = data?.Cpf;

            if (string.IsNullOrWhiteSpace(cpf))
            {
                return new BadRequestObjectResult(new
                {
                    message = "Please provide a CPF in the request body. Example: { \"cpf\": \"12345678909\" }"
                });
            }

            string normalizedCpf = NormalizeCpf(cpf);
            if (normalizedCpf.Length != 11 || !normalizedCpf.All(char.IsDigit))
            {
                return new BadRequestObjectResult(new
                {
                    cpf = cpf,
                    valid = false,
                    message = "CPF must contain exactly 11 digits."
                });
            }

            bool isValid = IsValidCpf(normalizedCpf);
            return new OkObjectResult(new
            {
                cpf = normalizedCpf,
                valid = isValid,
                message = isValid ? "CPF is valid." : "CPF is invalid."
            });
        }

        private static string NormalizeCpf(string cpf)
        {
            return new string(cpf.Where(char.IsDigit).ToArray());
        }

        private static bool IsValidCpf(string cpf)
        {
            if (cpf.Length != 11)
            {
                return false;
            }

            if (cpf.Distinct().Count() == 1)
            {
                return false;
            }

            int firstDigit = CalculateCheckDigit(cpf, 9, 10);
            int secondDigit = CalculateCheckDigit(cpf, 10, 11);

            return cpf[9] - '0' == firstDigit && cpf[10] - '0' == secondDigit;
        }

        private static int CalculateCheckDigit(string cpf, int length, int weightStart)
        {
            int sum = 0;
            for (int i = 0; i < length; i++)
            {
                sum += (cpf[i] - '0') * (weightStart - i);
            }

            int remainder = sum % 11;
            return remainder < 2 ? 0 : 11 - remainder;
        }

        private sealed class CpfValidationRequest
        {
            [JsonProperty("cpf")]
            public string Cpf { get; set; }
        }
    }
}
