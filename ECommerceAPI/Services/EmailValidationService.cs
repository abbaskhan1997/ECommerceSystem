using DnsClient;

namespace ECommerceAPI.Services
{
    public class EmailValidationService
    {
        private readonly LookupClient _lookupClient = new LookupClient();

        public async Task<bool> IsValidDomainAsync (string email)
        {
            try
            {
                var domain = email.Split('@').Last();

                var result = await _lookupClient.QueryAsync(
                    domain, QueryType.MX);

                if ((int)result.Header.ResponseCode == 3)
                {
                    return false;
                }

                if (result.HasError)
                {
                    throw new InvalidOperationException(
                        "Unable to verify email domain. Please try again.");
                }

                var mxRecords = result.Answers.MxRecords().ToList();

                if (mxRecords.Any())
                {
                    return mxRecords.Any(mx => mx.Exchange.Value != ".");
                }

                var aResult = await _lookupClient.QueryAsync(
                    domain, QueryType.A);

                if (aResult.HasError)
                {
                    throw new InvalidOperationException(
                        "Unable to verify email domain. Please try again.");
                }

                if (aResult.Answers.ARecords().Any())
                {
                    return true;
                }

                var aaaaResult = await _lookupClient.QueryAsync(
                    domain, QueryType.AAAA);

                if (aaaaResult.HasError)
                {
                    throw new InvalidOperationException(
                        "Unable to verify email domain. Please try again.");
                }

                return aaaaResult.Answers.AaaaRecords().Any();
            }
            catch (DnsResponseException ex)
            {
                throw new InvalidOperationException(
                    "Unable to verify email domain. Please try again.", ex);
            }
        }
    }
}