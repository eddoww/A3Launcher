using System;
using System.Collections.Specialized;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace System.Net
{
    /// <summary>
    /// A WebClient that maintains cookies between requests.
    /// </summary>
    public class CookieAwareWebClient : WebClient
    {
        /// <summary>
        /// Logs in to a website using POST with form data.
        /// </summary>
        /// <param name="loginPageAddress">The login URL.</param>
        /// <param name="loginData">The form data to post.</param>
        /// <returns>A task representing the asynchronous operation with login success status.</returns>
        public async Task<bool> LoginAsync(string loginPageAddress, NameValueCollection loginData)
        {
            if (string.IsNullOrWhiteSpace(loginPageAddress))
            {
                throw new ArgumentException("Login address cannot be empty.", nameof(loginPageAddress));
            }

            if (loginData == null || loginData.Count == 0)
            {
                throw new ArgumentNullException(nameof(loginData));
            }

            try
            {
                var request = (HttpWebRequest)WebRequest.Create(loginPageAddress);
                request.Method = "POST";
                request.ContentType = "application/x-www-form-urlencoded";

                // Properly encode form data
                var formData = string.Join("&",
                    loginData.AllKeys.Select(key =>
                        $"{Uri.EscapeDataString(key)}={Uri.EscapeDataString(loginData[key])}"));

                var buffer = Encoding.UTF8.GetBytes(formData);
                request.ContentLength = buffer.Length;

                CookieContainer = new CookieContainer();
                request.CookieContainer = CookieContainer;

                using (var requestStream = await request.GetRequestStreamAsync())
                {
                    await requestStream.WriteAsync(buffer, 0, buffer.Length);
                }

                using (var response = await request.GetResponseAsync())
                {
                    var httpResponse = (HttpWebResponse)response;
                    return httpResponse.StatusCode == HttpStatusCode.OK;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CookieAwareWebClient"/> class with a specific cookie container.
        /// </summary>
        /// <param name="container">The cookie container to use.</param>
        public CookieAwareWebClient(CookieContainer container)
        {
            CookieContainer = container ?? throw new ArgumentNullException(nameof(container));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CookieAwareWebClient"/> class.
        /// </summary>
        public CookieAwareWebClient()
            : this(new CookieContainer())
        {
        }

        /// <summary>
        /// Gets the cookie container for this client.
        /// </summary>
        public CookieContainer CookieContainer { get; private set; }

        /// <summary>
        /// Gets the web request with cookie support.
        /// </summary>
        /// <param name="address">The URI to request.</param>
        /// <returns>A WebRequest with cookie support.</returns>
        protected override WebRequest GetWebRequest(Uri address)
        {
            var request = (HttpWebRequest)base.GetWebRequest(address);
            if (request != null)
            {
                request.CookieContainer = CookieContainer;
            }
            return request;
        }
    }
}