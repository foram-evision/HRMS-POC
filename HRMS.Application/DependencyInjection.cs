using System.Reflection;
using FluentValidation;
// using FluentValidation.AspNetCore;
using HRMS.Application.Interfaces;
using HRMS.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace HRMS.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Register validators
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        // Enable automatic FluentValidation execution
        //  services.AddFluentValidationAutoValidation();

        // Services
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IEmployeeService, EmployeeService>();
        services.AddScoped<IHRService, HRService>();
        services.AddScoped<IOrganizationService, OrganizationService>();

        return services;
    }
}