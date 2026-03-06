using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

namespace az204_DIO_Bootcamp_valida_cpf
{
    public class validaCPFv1
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        [Function("validaCPFv1")]
        public async Task<HttpResponseData> Run(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = "cpf/validate")] HttpRequestData req,
            FunctionContext context)
        {
            ILogger log = context.GetLogger("validaCPFv1");
            log.LogInformation("CPF validation request received.");

            string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            CpfValidationRequest? data = JsonSerializer.Deserialize<CpfValidationRequest>(requestBody, JsonOptions);
            string? cpf = data?.Cpf;

            if (string.IsNullOrWhiteSpace(cpf))
            {
                HttpResponseData missingCpfResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await missingCpfResponse.WriteAsJsonAsync(new
                {
                    message = "Please provide a CPF in the request body. Example: { \"cpf\": \"12345678909\" }"
                });
                return missingCpfResponse;
            }

            string normalizedCpf = NormalizeCpf(cpf);
            if (normalizedCpf.Length != 11 || !normalizedCpf.All(char.IsDigit))
            {
                HttpResponseData invalidFormatResponse = req.CreateResponse(HttpStatusCode.BadRequest);
                await invalidFormatResponse.WriteAsJsonAsync(new
                {
                    cpf = cpf,
                    valid = false,
                    message = "CPF must contain exactly 11 digits."
                });
                return invalidFormatResponse;
            }

            bool isValid = IsValidCpf(normalizedCpf);
            HttpResponseData response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteAsJsonAsync(new
            {
                cpf = normalizedCpf,
                valid = isValid,
                message = isValid ? "CPF is valid." : "CPF is invalid."
            });
            return response;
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
            public string? Cpf { get; set; }
        }
    }
}
