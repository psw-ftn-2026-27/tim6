import { Component, computed, input, output } from '@angular/core';
import { AudienceMemberDto } from '../../api/social-api-types';

// All sizes are percentages of the drawing's width, so the same numbers fit every screen.
// The drawing is a square and its middle is at (50, 50).
const OUTER_RADIUS = 50;
const LARGEST_DOT = 10.5;
const SMALLEST_INNER_RADIUS = 24;
const LARGEST_INNER_RADIUS = 37;

// Room without dots: around the name in the middle, and along the edges of both circles.
const CENTER_LABEL_RADIUS = 12.5;
const INNER_EDGE = 1;
const OUTER_EDGE = 4.5;

// The distance between the middles of two neighbouring dots, for a dot of size 1.
const SPACING = 1.2;

interface Dot {
  member: AudienceMemberDto;
  left: number;
  top: number;
}

interface Layout {
  dotSize: number;
  innerRadius: number;
  dots: Dot[];
}

@Component({
  selector: 'app-audience-circles',
  styleUrl: './audience-circles.scss',
  templateUrl: './audience-circles.html',
})
export class AudienceCircles {
  readonly members = input.required<AudienceMemberDto[]>();
  readonly returningCount = input.required<number>();
  readonly oneTourCount = input.required<number>();
  readonly selectedId = input.required<string | null>();
  readonly memberSelected = output<string>();

  protected readonly layout = computed(() => layOut(this.members()));

  protected label(member: AudienceMemberDto): string {
    return member.email ?? member.touristId;
  }

  protected initial(member: AudienceMemberDto): string {
    return this.label(member).charAt(0).toUpperCase();
  }

  protected circleName(member: AudienceMemberDto): string {
    return member.circle === 'Returning' ? 'returning' : 'one tour';
  }
}

// Starts with large dots and makes them smaller until everybody fits. For each dot size the
// inner circle grows as much as the returning members need, and the outer ring gets the rest.
function layOut(members: AudienceMemberDto[]): Layout {
  const returning = members.filter((member) => member.circle === 'Returning');
  const oneTour = members.filter((member) => member.circle === 'OneTour');

  let dotSize = LARGEST_DOT;
  while (true) {
    for (let radius = SMALLEST_INNER_RADIUS; radius <= LARGEST_INNER_RADIUS; radius++) {
      const innerRows = findRows(
        returning.length,
        CENTER_LABEL_RADIUS,
        radius - INNER_EDGE,
        dotSize,
      );
      const outerRows = findRows(
        oneTour.length,
        radius + INNER_EDGE,
        OUTER_RADIUS - OUTER_EDGE,
        dotSize,
      );
      if (innerRows !== null && outerRows !== null) {
        const dots = [...placeDots(returning, innerRows), ...placeDots(oneTour, outerRows)];
        return { dotSize, innerRadius: radius, dots };
      }
    }
    dotSize = dotSize * 0.96;
  }
}

// The radii of the fewest rows that hold `count` dots between two radii, or null if they do not fit.
function findRows(count: number, from: number, to: number, dotSize: number): number[] | null {
  const spacing = dotSize * SPACING;
  const mostRows = Math.floor((to - from) / spacing);

  for (let rowCount = 1; rowCount <= mostRows; rowCount++) {
    const rowWidth = (to - from) / rowCount;
    const radii: number[] = [];
    for (let row = 0; row < rowCount; row++) {
      radii.push(to - rowWidth * (row + 0.5));
    }
    // A row is as long as its circumference, 2 * PI * radius.
    if (count * spacing <= 2 * Math.PI * sum(radii)) {
      return radii;
    }
  }
  return null;
}

// Longer rows get more members, and the members of one row stand at equal angles.
function placeDots(members: AudienceMemberDto[], radii: number[]): Dot[] {
  const dots: Dot[] = [];
  let remaining = members;

  radii.forEach((radius, row) => {
    const share = radius / sum(radii.slice(row));
    const rowMembers = remaining.slice(0, Math.round(remaining.length * share));
    remaining = remaining.slice(rowMembers.length);

    rowMembers.forEach((member, index) => {
      // The first dot is at the upper right, because the outer circle's name is at the top.
      const angle = -Math.PI / 4 + (2 * Math.PI * index) / rowMembers.length;
      dots.push({
        member,
        left: 50 + radius * Math.cos(angle),
        top: 50 + radius * Math.sin(angle),
      });
    });
  });
  return dots;
}

function sum(numbers: number[]): number {
  return numbers.reduce((total, number) => total + number, 0);
}
