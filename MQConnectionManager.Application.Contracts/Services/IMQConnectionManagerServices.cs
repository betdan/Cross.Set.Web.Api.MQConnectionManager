namespace ScheduledableCreditCard.Application.Contracts.Services
{
    using MQConnectionManager.Business.Models.RequestResponse.Request;
    using MQConnectionManager.Business.Models.RequestResponse.Response;

    public interface IMQConnectionManagerServices
    {
        Task<ServiceResult> EjecutaServicioAsync(ApplicationDto req);

    }
}

