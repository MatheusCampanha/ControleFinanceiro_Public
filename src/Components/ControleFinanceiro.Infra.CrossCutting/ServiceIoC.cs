using ControleFinanceiro.Domain.Cards.Handlers;
using ControleFinanceiro.Domain.Cards.Interface.Handlers;
using ControleFinanceiro.Domain.Cards.Interface.Repositories;
using ControleFinanceiro.Domain.Categories.Handlers;
using ControleFinanceiro.Domain.Categories.Interfaces.Handlers;
using ControleFinanceiro.Domain.Categories.Interfaces.Repositories;
using ControleFinanceiro.Domain.Core.Databases.Interfaces;
using ControleFinanceiro.Domain.Expenses.Handlers;
using ControleFinanceiro.Domain.Expenses.Interfaces.Handlers;
using ControleFinanceiro.Domain.Expenses.Interfaces.Repositories;
using ControleFinanceiro.Domain.Installments.Handlers;
using ControleFinanceiro.Domain.Installments.Interfaces.Handlers;
using ControleFinanceiro.Domain.Installments.Interfaces.Repositories;
using ControleFinanceiro.Domain.Overviews.Handlers;
using ControleFinanceiro.Domain.Overviews.Interfaces.Handlers;
using ControleFinanceiro.Infra.Data.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace ControleFinanceiro.Infra.CrossCutting
{
    public static class ServiceIoC
    {
        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            #region Handlers

            services.AddScoped<ICardHandler, CardHandler>();
            services.AddScoped<ICategoryHandler, CategoryHandler>();
            services.AddScoped<IInstallmentHandler, InstallmentHandler>();
            services.AddScoped<IOverviewHandler, OverviewHandler>();
            services.AddScoped<IExpenseHandler, ExpenseHandler>();

            #endregion Handlers

            #region Repositories

            services.AddScoped<ICardRepository, CardRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IInstallmentRepository, InstallmentRepository>();
            services.AddScoped<IExpenseRepository, ExpenseRepository>();
            services.AddScoped<IDatabaseRepository, DatabaseRepository>();

            #endregion Repositories

            return services;
        }
    }
}