import { bootstrapApplication } from '@angular/platform-browser';
import { appConfig } from './app/app.config';
import { App } from './app/app';
import { AppService } from './app/services/app.service';

bootstrapApplication(App, appConfig)
  .catch((err) => console.error(err));
