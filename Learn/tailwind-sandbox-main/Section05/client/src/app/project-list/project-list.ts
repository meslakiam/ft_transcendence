import { Component, inject, output, signal } from '@angular/core';
import { ProjectType } from '../types/projectsType';
import { AppService } from '../app.service';

@Component({
  imports: [],
  selector: 'app-project-list',
  styleUrl: './project-list.css',
  templateUrl: './project-list.html',
})
export class ProjectList {

  constructor(public appService: AppService) { 
  }
  
  onProjectSelected(projectType: ProjectType) {
    this.appService.state.set(projectType);
  }
}
