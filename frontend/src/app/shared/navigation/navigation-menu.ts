import { Injectable, InjectionToken, Provider, computed, inject } from '@angular/core';
import { Auth } from '../../core/auth/auth';

// 'guest' is a user who is not signed in.
export type NavigationRole = 'guest' | 'explorer' | 'administrator';

export type NavigationGroupKey = 'exploration' | 'games' | 'social' | 'payment' | 'administration';

export interface NavigationItem {
  name: string;
  address: string;
  // At least one role: the compiler rejects an empty array.
  roles: [NavigationRole, ...NavigationRole[]];
}

export interface NavigationGroup {
  key: NavigationGroupKey;
  startItem: NavigationItem;
  items: NavigationItem[];
}

// What the header shows for the current user: a name that opens items, or, for a module that has
// registered no group, a plain link to its start page.
export interface VisibleNavigationGroup {
  key: NavigationGroupKey;
  name: string;
  link: string | null;
  items: NavigationItem[];
}

interface GroupDefinition {
  key: NavigationGroupKey;
  name: string;
  defaultLink: string | null;
}

// The order of the groups in the header, whatever the order in app.config.ts.
const GROUP_DEFINITIONS: GroupDefinition[] = [
  { key: 'exploration', name: 'Exploration', defaultLink: '/exploration' },
  { key: 'games', name: 'Games', defaultLink: '/games' },
  { key: 'social', name: 'Social', defaultLink: '/social' },
  { key: 'payment', name: 'Payment', defaultLink: '/payment' },
  { key: 'administration', name: 'Administration', defaultLink: null },
];

// Not exported, so that every group goes through provideNavigation, which checks its type.
const NAVIGATION_GROUPS = new InjectionToken<NavigationGroup[]>('Navigation groups');

export function provideNavigation(group: NavigationGroup): Provider {
  return { provide: NAVIGATION_GROUPS, useValue: group, multi: true };
}

@Injectable({ providedIn: 'root' })
export class NavigationMenu {
  private readonly auth = inject(Auth);
  private readonly registeredGroups = inject(NAVIGATION_GROUPS, { optional: true }) ?? [];

  readonly groups = computed(() => {
    const user = this.auth.user();
    const roles = user === null ? ['guest'] : user.roles;
    const visibleGroups: VisibleNavigationGroup[] = [];

    for (const { key, name, defaultLink } of GROUP_DEFINITIONS) {
      if (this.isRegistered(key)) {
        const items = this.itemsOf(key).filter((item) =>
          item.roles.some((role) => roles.includes(role)),
        );
        if (items.length > 0) {
          visibleGroups.push({ key, name, link: null, items });
        }
      } else if (defaultLink !== null && user !== null) {
        visibleGroups.push({ key, name, link: defaultLink, items: [] });
      }
    }
    return visibleGroups;
  });

  constructor() {
    const keys = this.registeredGroups.map((group) => group.key);
    if (new Set(keys).size !== keys.length) {
      throw new Error('A navigation group is registered more than once.');
    }
    const addresses = keys.flatMap((key) => this.itemsOf(key)).map((item) => item.address);
    if (new Set(addresses).size !== addresses.length) {
      throw new Error('A navigation address is registered more than once.');
    }
  }

  // The group a page belongs to: its address is one of the group's addresses or lies below one.
  groupOf(pageAddress: string): NavigationGroupKey | null {
    const definition = GROUP_DEFINITIONS.find(({ key, defaultLink }) => {
      const addresses = this.itemsOf(key).map((item) => item.address);
      if (defaultLink !== null) {
        addresses.push(defaultLink);
      }
      return addresses.some(
        (address) => pageAddress === address || pageAddress.startsWith(address + '/'),
      );
    });
    return definition?.key ?? null;
  }

  private isRegistered(key: NavigationGroupKey): boolean {
    return this.registeredGroups.some((group) => group.key === key);
  }

  // The start item is always first.
  private itemsOf(key: NavigationGroupKey): NavigationItem[] {
    const group = this.registeredGroups.find((registered) => registered.key === key);
    return group === undefined ? [] : [group.startItem, ...group.items];
  }
}
