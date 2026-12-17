using VCC.Contracts.Common;
using VCC.Contracts.Communication;
using VCC.Web.Services;

namespace VCC.Web.Modules.Communication;

public class CommunicationApi(HttpClient http, AuthSession session) : ApiClientBase(http, session)
{
    public Task<ApiResult<object>> SubmitContactAsync(ContactRequest r) => PostAsync<object>("api/communication/contact", r);
    public Task<ApiResult<PagedResult<ContactMessageDto>>> MessagesAsync(string? status, int page, int pageSize) =>
        GetAsync<PagedResult<ContactMessageDto>>("api/communication/messages" + Qs(("status", status), ("page", page), ("pageSize", pageSize)));
    public Task<ApiResult<object>> SetMessageStatusAsync(string id, string status) =>
        SendAsync<object>(HttpMethod.Patch, $"api/communication/messages/{Uri.EscapeDataString(id)}/status", new UpdateMessageStatusRequest { Status = status });
    public Task<ApiResult<PagedResult<EmailLogDto>>> EmailLogsAsync(string? status, string? eventType, int page, int pageSize) =>
        GetAsync<PagedResult<EmailLogDto>>("api/communication/email-logs" + Qs(("status", status), ("eventType", eventType), ("page", page), ("pageSize", pageSize)));
}
