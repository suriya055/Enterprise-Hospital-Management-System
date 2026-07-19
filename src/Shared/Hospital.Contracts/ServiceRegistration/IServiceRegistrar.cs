using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Hospital.Contracts.ServiceRegistration;

public interface IServiceRegistrar
{
    IServiceCollection Register(IServiceCollection services, IConfiguration configuration);
}
