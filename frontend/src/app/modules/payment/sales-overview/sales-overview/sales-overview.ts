import { httpResource } from '@angular/common/http';
import { Component, computed } from '@angular/core';
import { RouterLink } from '@angular/router';
import { serverMessage } from '../../../../shared/util/server-message';
import { SalesOverviewDto } from '../../api/payment-api-types';

@Component({
  imports: [RouterLink],
  selector: 'app-sales-overview',
  styleUrl: './sales-overview.scss',
  templateUrl: './sales-overview.html',
})
export class SalesOverview {
  // The server reads the author from the sign-in token, so the page can only ask for its own overview.
  protected readonly overview = httpResource<SalesOverviewDto>(() => '/api/payment/sales/mine');

  protected readonly loadError = computed(() =>
    this.overview.error()
      ? serverMessage(this.overview.error(), 'Pregled prodaje nije moguće učitati.')
      : null,
  );

  // Every tied best seller is shown, so their names are joined into one line.
  protected bestSellerNames(overview: SalesOverviewDto): string {
    return overview.bestSellers.map((product) => product.name).join(', ');
  }
}
