import { httpResource } from '@angular/common/http';
import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';
import { MyExperienceDto } from '../../api/social-api-types';

@Component({
  imports: [RouterLink],
  selector: 'app-my-experiences',
  styleUrl: './my-experiences.scss',
  templateUrl: './my-experiences.html',
})
export class MyExperiences {
  protected readonly experiences = httpResource<MyExperienceDto[]>(
    () => '/api/social/experiences/mine',
  );
}
