"""Ugradjuje 30 namernih kvarova (mutacija) u KOPIJU modula Payment.

Kvar bira promenljiva okruzenja MUT (npr. MUT=C2), pa je dovoljna jedna izgradnja.
Bez nje kod radi kao original. Nikad ne pokretati nad pravim repozitorijumom:
koristiti pokreni-mutacije.sh, koji sam pravi kopiju.

Upotreba: python mutacije.py <koren kopije> [<folder sa predlozenim testovima>]
"""
import sys
from pathlib import Path

ROOT = Path(sys.argv[1])
MODULE = ROOT / 'backend/Modules/Payment'
if (ROOT / '.git').exists():
    sys.exit('Odbijeno: ovo je pravi repozitorijum, a ne kopija.')

CHECKOUT = 'Payment.Domain/Carts/CartCheckout.cs'
WALLET = 'Payment.Application/MyWallet/MyWalletQueries.cs'
TOKENS = 'Payment.Infrastructure/Persistence/PurchaseTokens/PurchaseTokenRepository.cs'
OFFER = 'Payment.Infrastructure/Persistence/Products/ProductReadRepository.cs'
SERVICE = 'Payment.Application/DiscountAuthoring/DiscountAuthoringService.cs'
COMMAND_TESTS = 'Payment.Tests/Integration/DiscountAuthoring/DiscountAuthoringCommandTests.cs'
QUERY_TESTS = 'Payment.Tests/Integration/DiscountAuthoring/DiscountAuthoringQueryTests.cs'
CHECKOUT_TESTS = 'Payment.Tests/Unit/Carts/CartCheckoutTests.cs'


def read(path):
    return (MODULE / path).read_text(encoding='utf-8-sig')


def write(path, text):
    (MODULE / path).write_text(text, encoding='utf-8')


def replace(path, old, new, after=None):
    """Menja tacno jedno mesto; uz `after` prvo pojavljivanje posle tog teksta."""
    text = read(path)
    if after is None:
        assert text.count(old) == 1, f'{path}: {text.count(old)} pojavljivanja: {old}'
        start = text.index(old)
    else:
        start = text.index(old, text.index(after))
    write(path, text[:start] + new + text[start + len(old):])


# --- Mesta koja su pri citanju delovala nezasticeno ---
replace(WALLET, 'tokens.Any(token => token.RegularPrice is null)',
        '(Mut.On("A1") ? tokens.Any() : tokens.Any(token => token.RegularPrice is null))')
replace('Payment.Application/DiscountAuthoring/DiscountTiersDto.cs',
        'new DiscountTierDto(item.BuyerCount, item.Percentage)',
        '(Mut.On("B1") ? new DiscountTierDto(item.Percentage, item.BuyerCount)'
        ' : new DiscountTierDto(item.BuyerCount, item.Percentage))')
replace('Payment.Domain/Discounts/DiscountTier.cs', 'percentage is < 1 or > 100',
        '(percentage is < 1 or > 100) || (Mut.On("B4") && percentage == 100) || (Mut.On("B5") && percentage == 1)')
replace(CHECKOUT,
        'seenPrices.TryGetValue(item.EntityId, out var seenPrice) && item.OriginalPrice <= seenPrice',
        '(!seenPrices.TryGetValue(item.EntityId, out var seenPrice) ? Mut.On("C1")'
        ' : (Mut.On("C2") ? item.PriceAfterCoupon : item.OriginalPrice) <= seenPrice)')
replace(CHECKOUT,
        '''            && discount.ProductIds.Contains(product.Id)
            && discount.StatusOn(today) == DiscountStatus.Active);''',
        '''            && (Mut.On("C5") || discount.ProductIds.Contains(product.Id))
            && ((Mut.On("C3") && discount.StatusOn(today) == DiscountStatus.Scheduled)
                || discount.StatusOn(today) == DiscountStatus.Active));''')
replace(CHECKOUT,
        '''.Where(discount => discount.ProductIds.Contains(product.Id)
                    && discount.StatusOn(today) != DiscountStatus.Scheduled)''',
        '''.Where(discount => (Mut.On("C4") || discount.ProductIds.Contains(product.Id))
                    && (Mut.On("K11")
                        ? discount.StatusOn(today) == DiscountStatus.Active
                        : discount.StatusOn(today) != DiscountStatus.Scheduled))''')
replace(CHECKOUT,
        '''.FirstOrDefault(discount => discount.StatusOn(today) == DiscountStatus.Active);
                prices''',
        '''.FirstOrDefault(discount => discount.StatusOn(today) == DiscountStatus.Active
                        && !(Mut.On("C6") && discount.Tiers is null));
                prices''')
replace('Payment.Application/Catalog/CatalogQueries.cs',
        '.Where(discount => discount.StatusOn(today) == DiscountStatus.Active)',
        '.Where(discount => discount.StatusOn(today) == DiscountStatus.Active'
        ' && !(Mut.On("C7") && discount.Tiers is not null))')

# --- Kontrolni kvarovi glavnih pravila ---
replace('Payment.Domain/Discounts/DiscountTiers.cs', 'takenSeatCount < SeatsThrough(tier)',
        '(takenSeatCount < SeatsThrough(tier) || (Mut.On("K1") && takenSeatCount == SeatsThrough(tier)))')
replace(CHECKOUT, '        TakeSeats(productsInCart', '        if (!Mut.On("K2")) TakeSeats(productsInCart')
replace(CHECKOUT, '        EnsureNoPriceIsHigherThanSeen(cartPrice',
        '        if (!Mut.On("K3")) EnsureNoPriceIsHigherThanSeen(cartPrice')
replace(CHECKOUT, 'discount => discount.Tiers is null && discount.StatusOn',
        'discount => (Mut.On("K4") || discount.Tiers is null) && discount.StatusOn')
replace(CHECKOUT, 'currentPrices[item.EntityId], discountedProduct',
        '(Mut.On("K5") ? item.Price : currentPrices[item.EntityId]), discountedProduct')
replace(CHECKOUT, 'product => product.EntityId, product => product.Price);',
        'product => product.EntityId, product => Mut.On("K6")'
        ' ? cartPrice.Items.Single(item => item.EntityId == product.EntityId).OriginalPrice : product.Price);')
replace(TOKENS, '.Where(token => token.UserId == userId).ToListAsync()',
        '.Where(token => all || token.UserId == userId).ToListAsync()')
replace(TOKENS, 'GetByUserIdAsync(Guid userId)\n    {',
        'GetByUserIdAsync(Guid userId)\n    {\n        var all = Mut.On("K7");')
replace(WALLET, 'tokens.Count,',
        'Mut.On("K8") ? wallet.Payments.Count(payment => payment.Price > 0) : tokens.Count,')
replace(WALLET, 'wallet.Payments.Sum(payment => payment.Price)',
        'wallet.Payments.Sum(payment => payment.Price) + (Mut.On("K9")'
        ' ? -wallet.Transactions.Where(item => item.Amount < 0).Sum(item => item.Amount) : 0)')
replace(OFFER, '.Sum(other => other.BuyerCount)', '.Sum(other => other.BuyerCount) + offByOne')
replace(OFFER, '        var inOffer = _dbContext',
        '        var offByOne = Mut.On("K10") ? 1 : 0;\n        var inOffer = _dbContext')
replace('Payment.Domain/PurchaseTokens/PurchaseToken.cs', 'if (RegularPrice is not null)',
        'if (RegularPrice is not null && !Mut.On("K13"))')
replace('Payment.Domain/Discounts/Discount.cs', 'EnsureIsScheduled(today);',
        'if (!Mut.On("K15")) EnsureIsScheduled(today);',
        after='public void Change(\n        IReadOnlyCollection<Guid> productIds,\n        DiscountTiers tiers')

# Vlasnistvo (B2, B3), preklapanje (K12, K14) i zakazivanje poslova (B6, B7).
for method, owner, overlap, jobs in (('CreateTieredDiscountAsync', 'B2', 'K12', 'B6'),
                                     ('ChangeTieredDiscountAsync', 'B3', 'K14', 'B7')):
    for mutant, call in ((owner, '_conflictChecker.EnsureProductsAreOwnedAndInOffer('),
                         (overlap, '_conflictChecker.EnsureNoOverlap('),
                         (jobs, 'await ScheduleJobsAsync(discount)')):
        replace(SERVICE, call, f'if (!Mut.On("{mutant}")) {call}', after=method)

write('Payment.Domain/Mut.cs', '''namespace Payment;

public static class Mut
{
    private static readonly string? Active = System.Environment.GetEnvironmentVariable("MUT");

    public static bool On(string id) => Active == id;
}
''')

# --- Predlozeni testovi (samo ako je zadat folder) ---
if len(sys.argv) > 2:
    proposals = Path(sys.argv[2])
    marker = '    private static Product CreateGroupProduct()\n'
    unit = (proposals / 'CartCheckoutTests.dodatak.cs').read_text(encoding='utf-8')
    replace(CHECKOUT_TESTS, marker, unit + '\n' + marker)
    integration = (proposals / 'DiscountAuthoringCommandTests.dodatak.cs').read_text(encoding='utf-8')
    write(COMMAND_TESTS, read(COMMAND_TESTS).rstrip()[:-1] + '\n' + integration + '}\n')
    for subject, tiers in (('listed', '[new(3, 30), new(10, 20), new(5, 10)], 5'),
                           ('report', '[new(5, 50), new(10, 25)], 0')):
        replace(QUERY_TESTS, f'{subject}.Tiers.Should().BeEquivalentTo(DiscountTiersDto.From(seeded.Tiers)',
                f'{subject}.Tiers.Should().BeEquivalentTo(new DiscountTiersDto({tiers})')
