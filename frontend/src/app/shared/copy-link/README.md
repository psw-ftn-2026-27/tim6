# Dugme za kopiranje linka

`<app-copy-link />` kopira punu adresu trenutne stranice, npr.
`http://localhost:4200/social/experiences/<id>`, i oko dve sekunde ispod dugmeta piše
„Link copied“. Ako pregledač ne dozvoli kopiranje, piše „Could not copy the link“.

Komponenta nema ulaze ni izlaze. Stranica je samo postavi u svoj šablon i uveze je:

```ts
import { CopyLink } from '../../../../shared/copy-link/copy-link';

@Component({
  imports: [CopyLink],
  // ...
})
export class ExperienceDetail {}
```

```html
<app-copy-link />
```

Adresu stranice čita i u clipboard je upisuje sama komponenta, jer su oba van Angular podskupa koji
učimo. Zato stranica ne prosleđuje link i ne zna kako se kopira.

Kopiranje radi na `localhost`-u i preko `https`-a; pregledač ga ne dozvoljava na
nezaštićenoj adresi.
