import { Provider } from '@angular/core';
import { provideNavigation } from '../../shared/navigation/navigation-menu';

export function provideCoreNavigation(): Provider {
  return provideNavigation({
    key: 'administration',
    startItem: { name: 'Jobs', address: '/admin/jobs', roles: ['administrator'] },
    items: [],
  });
}
