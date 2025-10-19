using ecommerce.DtoLayer.MessageDtos;

namespace ecommerce.WebUI.Services.MessageServices
{
    public interface IMessageService
    {    
        Task<List<ResultInboxMessageDto>> GetInboxMessageAsync(string id);
        Task<List<ResultSendboxMessageDto>> GetSendboxMessageAsync(string id);

    }
}
