namespace Recepten.Aspire.Web.Services;

public class AuthenticationHandler : DelegatingHandler
{
    private TokenStore token;
    public AuthenticationHandler(TokenStore token)
    {
        this.token = token; 
    }
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {

        if (!string.IsNullOrEmpty(token.Accesstoken))
        {
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer",token.Accesstoken);
        }
        
        return await  base.SendAsync(request, cancellationToken);
    }
}
