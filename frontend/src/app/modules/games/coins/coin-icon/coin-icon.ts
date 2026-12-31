import { Component } from '@angular/core';

// The picture of a Game coin, as large as the text it stands next to. The text beside it already
// says "Game coins", so the picture is hidden from screen readers.
@Component({
  selector: 'app-coin-icon',
  styleUrl: './coin-icon.scss',
  templateUrl: './coin-icon.html',
})
export class CoinIcon {}
