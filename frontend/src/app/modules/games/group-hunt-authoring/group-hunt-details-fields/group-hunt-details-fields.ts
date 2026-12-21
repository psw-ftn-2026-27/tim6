import { Component, computed, input, output } from '@angular/core';
import {
  FieldTree,
  FormField,
  max,
  maxLength,
  min,
  pattern,
  required,
  schema,
} from '@angular/forms/signals';
import {
  GeographicMap,
  MapCoordinate,
  MapPin,
} from '../../../../shared/geographic-map/geographic-map';
import { GroupHuntDetailsDto, LocationDto } from '../../api/games-api-types';

// The basic data of a hunt while it is being entered: a new form has no meeting point yet.
export interface GroupHuntDetailsInput {
  name: string;
  description: string;
  meetingPoint: LocationDto | null;
  meetingPointDescription: string;
  minGroupSize: number;
  maxGroupSize: number;
  xp: number;
}

export const EMPTY_GROUP_HUNT_DETAILS: GroupHuntDetailsInput = {
  name: '',
  description: '',
  meetingPoint: null,
  meetingPointDescription: '',
  minGroupSize: 2,
  maxGroupSize: 4,
  xp: 1,
};

const GROUP_SIZE_MESSAGE = 'A group has between 2 and 6 members.';
const XP_MESSAGE = 'XP must be between 1 and 100.';

// The rules on the basic data, shared by the create form and the edit section. That the smallest
// group is not larger than the largest is checked by the server; its message is shown above the form.
export const groupHuntDetailsSchema = schema<GroupHuntDetailsInput>((path) => {
  // required rejects only an empty value; pattern also rejects one made of spaces only.
  required(path.name, { message: 'Name is required.' });
  pattern(path.name, /\S/, { message: 'Name is required.' });
  maxLength(path.name, 200, { message: 'Name can have at most 200 characters.' });
  required(path.description, { message: 'Description is required.' });
  pattern(path.description, /\S/, { message: 'Description is required.' });
  required(path.meetingPoint, { message: 'Choose the meeting point on the map.' });
  required(path.meetingPointDescription, { message: 'Describe the meeting point.' });
  pattern(path.meetingPointDescription, /\S/, { message: 'Describe the meeting point.' });
  required(path.minGroupSize, { message: GROUP_SIZE_MESSAGE });
  min(path.minGroupSize, 2, { message: GROUP_SIZE_MESSAGE });
  max(path.minGroupSize, 6, { message: GROUP_SIZE_MESSAGE });
  required(path.maxGroupSize, { message: GROUP_SIZE_MESSAGE });
  min(path.maxGroupSize, 2, { message: GROUP_SIZE_MESSAGE });
  max(path.maxGroupSize, 6, { message: GROUP_SIZE_MESSAGE });
  required(path.xp, { message: XP_MESSAGE });
  min(path.xp, 1, { message: XP_MESSAGE });
  max(path.xp, 100, { message: XP_MESSAGE });
});

// The save button stays disabled until the form is valid, so the meeting point is set here.
export function toGroupHuntDetailsDto(value: GroupHuntDetailsInput): GroupHuntDetailsDto {
  return { ...value, meetingPoint: value.meetingPoint as LocationDto };
}

// The fields of a hunt's basic data. The page keeps the Signal Form and passes its field tree
// here; a map click is not typed text, so the page stores the chosen meeting point itself.
@Component({
  host: { class: 'stack' },
  imports: [FormField, GeographicMap],
  selector: 'app-group-hunt-details-fields',
  styleUrl: './group-hunt-details-fields.scss',
  templateUrl: './group-hunt-details-fields.html',
})
export class GroupHuntDetailsFields {
  readonly fields = input.required<FieldTree<GroupHuntDetailsInput>>();

  readonly meetingPointSelected = output<MapCoordinate>();

  protected readonly meetingPointPins = computed<MapPin[]>(() => {
    const meetingPoint = this.fields().meetingPoint().value();
    return meetingPoint === null ? [] : [meetingPoint];
  });
}
