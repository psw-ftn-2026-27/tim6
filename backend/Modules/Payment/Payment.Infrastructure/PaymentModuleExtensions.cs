using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Payment.Application;
using Payment.Application.Cart;
using Payment.Application.Carts;
using Payment.Application.Catalog;
using Payment.Application.CouponAuthoring;
using Payment.Application.Coupons;
using Payment.Application.DiscountAuthoring;
using Payment.Application.Discounts;
using Payment.Application.GiftCardBrowsing;
using Payment.Application.GiftCardSending;
using Payment.Application.GiftCards;
using Payment.Application.GroupPriceAuthoring;
using Payment.Application.GroupPurchases;
using Payment.Application.GroupPurchasing;
using Payment.Application.MyWallet;
using Payment.Application.Products;
using Payment.Application.Purchase;
using Payment.Application.PurchaseTokens;
using Payment.Application.SalesOverview;
using Payment.Application.WalletManagement;
using Payment.Application.Wallets;
using Payment.Contracts;
using Payment.Domain.Carts;
using Payment.Domain.Coupons;
using Payment.Domain.Discounts;
using Payment.Domain.GiftCards;
using Payment.Domain.GroupPurchases;
using Payment.Infrastructure.Persistence;
using Payment.Infrastructure.Persistence.Carts;
using Payment.Infrastructure.Persistence.Coupons;
using Payment.Infrastructure.Persistence.Discounts;
using Payment.Infrastructure.Persistence.GiftCards;
using Payment.Infrastructure.Persistence.GroupPurchases;
using Payment.Infrastructure.Persistence.Products;
using Payment.Infrastructure.Persistence.PurchaseTokens;
using Payment.Infrastructure.Persistence.Wallets;
using Shared.Infrastructure;

namespace Payment.Infrastructure;

public static class PaymentModuleExtensions
{
    public static IServiceCollection AddPaymentModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddPaymentNotificationTypes();
        services.AddModuleDbContext<PaymentDbContext>(configuration, "payment");
        services.AddHostedService<PaymentModuleInitializer>();
        services.AddAutoMapper(mapper => mapper.AddProfile<PaymentMapperProfile>());

        services.AddScoped<IUnitOfWork>(provider => provider.GetRequiredService<PaymentDbContext>());
        services.AddScoped<IWalletRepository, WalletRepository>();
        services.AddScoped<IWalletReadRepository, WalletReadRepository>();
        services.AddScoped<IGiftCardRepository, GiftCardRepository>();
        services.AddScoped<IGiftCardReadRepository, GiftCardReadRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IProductReadRepository, ProductReadRepository>();
        services.AddScoped<ICouponRepository, CouponRepository>();
        services.AddScoped<ICouponReadRepository, CouponReadRepository>();
        services.AddScoped<IDiscountRepository, DiscountRepository>();
        services.AddScoped<IDiscountReadRepository, DiscountReadRepository>();
        services.AddScoped<ICartRepository, CartRepository>();
        services.AddScoped<IPurchaseTokenRepository, PurchaseTokenRepository>();
        services.AddScoped<IPurchaseTokenReadRepository, PurchaseTokenReadRepository>();
        services.AddScoped<IGroupPurchaseRepository, GroupPurchaseRepository>();
        services.AddScoped<IGroupPurchaseReadRepository, GroupPurchaseReadRepository>();

        services.AddScoped<CartFiller>();
        services.AddScoped<CartCheckout>();
        services.AddScoped<CartRepricer>();

        services.AddScoped<MyWalletService>();
        services.AddScoped<MyWalletQueries>();
        services.AddScoped<WalletManagementService>();
        services.AddScoped<WalletManagementQueries>();
        services.AddScoped<GiftCardIssuer>();
        services.AddScoped<GiftCardSendingService>();
        services.AddScoped<GiftCardBrowsingQueries>();
        services.AddScoped<CatalogService>();
        services.AddScoped<CatalogQueries>();
        services.AddScoped<GroupPriceAuthoringService>();
        services.AddScoped<GroupPriceAuthoringQueries>();
        services.AddScoped<CouponIssuer>();
        services.AddScoped<CouponAuthoringService>();
        services.AddScoped<CouponAuthoringQueries>();
        services.AddScoped<DiscountConflictChecker>();
        services.AddScoped<DiscountAuthoringService>();
        services.AddScoped<DiscountAuthoringQueries>();
        services.AddScoped<CartService>();
        services.AddScoped<CartQueries>();
        services.AddScoped<PurchaseService>();
        services.AddScoped<PurchaseQueries>();
        services.AddScoped<GroupPurchaseOpener>();
        services.AddScoped<ShareIssuer>();
        services.AddScoped<GroupPurchasingService>();
        services.AddScoped<GroupPurchasingQueries>();
        services.AddScoped<SalesOverviewQueries>();

        services.AddScoped<IPaymentApi, PaymentApi>();

        services.AddJobHandler<DiscountStartHandler>();
        services.AddJobHandler<DiscountEndHandler>();

        return services;
    }
}
