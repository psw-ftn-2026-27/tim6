export type TransactionType = 'AdministratorDeposit' | 'TopUp' | 'Spending';

export interface TransactionDto {
  id: string;
  type: TransactionType;
  amount: number;
  createdAt: string;
  isCancelled: boolean;
  cancelledAt: string | null;
  cancellationReason: string | null;
}

export interface PaymentDto {
  id: string;
  entityId: string;
  name: string;
  price: number;
  paidAt: string;
}

export interface SaleIncomeDto {
  id: string;
  amount: number;
  receivedAt: string;
  productNames: string[];
}

export interface WalletDto {
  balance: number;
  transactions: TransactionDto[];
  payments: PaymentDto[];
  saleIncomes: SaleIncomeDto[];
  totalSpent: number;
  totalSavings: number;
  purchasedTourCount: number;
  hasPurchasesWithoutRegularPrice: boolean;
}

export interface WalletSummaryDto {
  id: string;
  email: string | null;
  balance: number;
}

export interface WalletDetailsDto {
  id: string;
  email: string | null;
  balance: number;
  transactions: TransactionDto[];
  saleIncomes: SaleIncomeDto[];
}

export interface DepositDto {
  amount: number;
}

export interface TopUpDto {
  amount: number;
}

export interface CancellationDto {
  reason: string;
}

export interface CreateGiftCardDto {
  recipientEmail: string;
  amount: number;
  message: string;
}

export type GiftCardStatus = 'Valid' | 'Redeemed' | 'Expired';

export interface GiftCardDto {
  id: string;
  senderId: string;
  senderEmail: string | null;
  recipientId: string;
  recipientEmail: string | null;
  amount: number;
  message: string;
  createdAt: string;
  expiresAt: string;
  status: GiftCardStatus;
}

export interface ProductDto {
  id: string;
  entityId: string;
  name: string;
  price: number;
}

export interface OfferGroupPriceDto {
  minParticipants: number;
  pricePerPerson: number;
}

export interface OfferProductDto {
  id: string;
  entityId: string;
  name: string;
  price: number;
  discountedPrice: number | null;
  discountPercentage: number | null;
  groupPrices: OfferGroupPriceDto[];
}

export interface GroupPriceTierDto {
  minParticipants: number;
  percentage: number;
}

export interface SetGroupPriceScaleDto {
  tiers: GroupPriceTierDto[];
}

export interface ProductGroupPricesDto {
  productId: string;
  productName: string;
  tiers: GroupPriceTierDto[];
}

export interface CreateCouponDto {
  productId: string | null;
  discountPercentage: number;
  expiresAt: string;
}

export interface CouponDto {
  id: string;
  ownerId: string;
  productId: string | null;
  productName: string | null;
  discountPercentage: number;
  validUntil: string;
  code: string;
}

export interface CartItemDto {
  entityId: string;
  name: string;
  priceWhenAdded: number;
  price: number;
  isPriceChanged: boolean;
  isAvailable: boolean;
  couponDiscount: number;
  priceAfterCoupon: number;
  tierPercentage: number | null;
  remainingSeats: number | null;
}

export interface CartDto {
  items: CartItemDto[];
  totalPrice: number;
  walletBalance: number;
  totalAfterCoupon: number;
  giftCardCoverage: number;
  walletCharge: number;
  giftCardWaste: number;
}

export interface PurchaseCartDto {
  seenPrices: Record<string, number>;
}

export interface PurchaseDto {
  id: string;
  entityId: string;
  name: string;
  purchasedAt: string;
}

export interface SaveDiscountDto {
  productIds: string[];
  percentage: number;
  start: string;
  end: string;
}

export interface DiscountTierDto {
  buyerCount: number;
  percentage: number;
}

export interface DiscountTiersDto {
  items: DiscountTierDto[];
  remainingPercentage: number;
}

export interface SaveTieredDiscountDto {
  productIds: string[];
  tiers: DiscountTiersDto;
  start: string;
  end: string;
}

export type DiscountStatus = 'Scheduled' | 'Active' | 'Ended';

export interface DiscountDto {
  id: string;
  products: ProductDto[];
  percentage: number | null;
  tiers: DiscountTiersDto | null;
  start: string;
  end: string;
  status: DiscountStatus;
}

export interface ProductSalesDto {
  productId: string;
  name: string;
  salesDuringDiscount: number;
  salesBeforeDiscount: number;
  isComparisonIncomplete: boolean;
}

export interface DiscountReportDto {
  percentage: number | null;
  tiers: DiscountTiersDto | null;
  start: string;
  end: string;
  precedingStart: string;
  precedingEnd: string;
  products: ProductSalesDto[];
}

export interface SoldProductDto {
  entityId: string;
  name: string;
  saleCount: number;
  earnings: number;
}

export interface OpenGroupPurchaseDto {
  productId: string;
  deadline: string;
  amount: number;
  giftCardId: string | null;
}

export interface AddParticipantDto {
  email: string;
}

export interface ContributeDto {
  amount: number;
  giftCardId: string | null;
}

export type GroupPurchaseStatus = 'Open' | 'Completed' | 'Expired';

export interface GroupPurchaseParticipantDto {
  userId: string;
  email: string | null;
  shareAmount: number | null;
  lacksCoverage: boolean;
  alreadyOwnsTour: boolean;
}

export interface GroupPurchaseDetailsDto {
  id: string;
  productName: string;
  groupPrice: number;
  coveredAmount: number;
  deadline: string;
  status: GroupPurchaseStatus;
  isOrganizer: boolean;
  myGiftCardId: string | null;
  participants: GroupPurchaseParticipantDto[];
}

export interface GroupPurchaseSummaryDto {
  id: string;
  productName: string;
  deadline: string;
  status: GroupPurchaseStatus;
  isOrganizer: boolean;
}

export interface SalesOverviewDto {
  totalEarnings: number;
  buyerCount: number;
  bestSellers: SoldProductDto[];
  soldProducts: SoldProductDto[];
  unsoldProducts: ProductDto[];
}
