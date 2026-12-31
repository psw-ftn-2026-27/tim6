import { Routes } from '@angular/router';
import { MyCart } from './cart/my-cart/my-cart';
import { ProductList } from './catalog/product-list/product-list';
import { CreateCoupon } from './coupon-authoring/create-coupon/create-coupon';
import { CouponList } from './coupon-authoring/coupon-list/coupon-list';
import { CreateDiscount } from './discount-authoring/create-discount/create-discount';
import { DiscountList } from './discount-authoring/discount-list/discount-list';
import { DiscountReport } from './discount-authoring/discount-report/discount-report';
import { GiftCardList } from './gift-card-browsing/gift-card-list/gift-card-list';
import { CreateGiftCard } from './gift-card-sending/create-gift-card/create-gift-card';
import { CreateGroupPrice } from './group-price-authoring/create-group-price/create-group-price';
import { GroupPriceList } from './group-price-authoring/group-price-list/group-price-list';
import { GroupPurchaseDetails } from './group-purchasing/group-purchase-details/group-purchase-details';
import { GroupPurchaseList } from './group-purchasing/group-purchase-list/group-purchase-list';
import { OpenGroupPurchase } from './group-purchasing/open-group-purchase/open-group-purchase';
import { Wallet } from './my-wallet/wallet/wallet';
import { PaymentHome } from './payment-home/payment-home';
import { MyPurchases } from './purchase/my-purchases/my-purchases';
import { SalesOverview } from './sales-overview/sales-overview/sales-overview';
import { WalletDetails } from './wallet-management/wallet-details/wallet-details';
import { WalletList } from './wallet-management/wallet-list/wallet-list';
import { roleGuard } from '../../core/auth/role-guard';

export const paymentRoutes: Routes = [
  { path: '', component: PaymentHome },
  { path: 'wallet', component: Wallet, canActivate: [roleGuard('explorer')] },
  { path: 'gift-cards/new', component: CreateGiftCard, canActivate: [roleGuard('explorer')] },
  { path: 'gift-cards', component: GiftCardList, canActivate: [roleGuard('explorer')] },
  { path: 'wallets', component: WalletList, canActivate: [roleGuard('administrator')] },
  { path: 'wallets/:id', component: WalletDetails, canActivate: [roleGuard('administrator')] },
  { path: 'catalog', component: ProductList },
  { path: 'coupons/new', component: CreateCoupon, canActivate: [roleGuard('explorer')] },
  { path: 'coupons', component: CouponList, canActivate: [roleGuard('explorer')] },
  { path: 'discounts/new', component: CreateDiscount },
  { path: 'discounts/:id/report', component: DiscountReport },
  { path: 'discounts', component: DiscountList },
  {
    path: 'group-prices/new',
    component: CreateGroupPrice,
    canActivate: [roleGuard('explorer')],
  },
  { path: 'group-prices', component: GroupPriceList, canActivate: [roleGuard('explorer')] },
  { path: 'cart', component: MyCart, canActivate: [roleGuard('explorer')] },
  { path: 'purchases', component: MyPurchases, canActivate: [roleGuard('explorer')] },
  {
    path: 'group-purchases/new/:productId',
    component: OpenGroupPurchase,
    canActivate: [roleGuard('explorer')],
  },
  {
    path: 'group-purchases/:id',
    component: GroupPurchaseDetails,
    canActivate: [roleGuard('explorer')],
  },
  {
    path: 'group-purchases',
    component: GroupPurchaseList,
    canActivate: [roleGuard('explorer')],
  },
  { path: 'sales', component: SalesOverview, canActivate: [roleGuard('explorer')] },
];
