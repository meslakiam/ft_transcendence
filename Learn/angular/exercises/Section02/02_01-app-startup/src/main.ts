import { bootstrapApplication } from '@angular/platform-browser';
import { appConfig } from './app/app.config';
import { ClosedSign } from './app/closed-sign';
// import { App } from './app/app';

bootstrapApplication(ClosedSign, appConfig)
// bootstrapApplication(App, appConfig)
    .catch((err) => console.error(err));
