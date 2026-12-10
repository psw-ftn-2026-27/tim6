import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

// For now the page only leads to the author's own collections.
@Component({
  imports: [RouterLink],
  selector: 'app-collections-home',
  styleUrl: './collections-home.scss',
  templateUrl: './collections-home.html',
})
export class CollectionsHome {}
