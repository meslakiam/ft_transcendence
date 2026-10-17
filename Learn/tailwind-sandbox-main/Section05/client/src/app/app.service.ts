import { Injectable, signal } from "@angular/core";
import { ProjectType } from "./types/projectsType";



@Injectable({ providedIn: 'root'})
export class AppService {
  state = signal<ProjectType>("pricing");

  onBackClick() {
    this.state.set('list');
  }
}
