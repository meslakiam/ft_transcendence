// import { bootstrapApplication } from '@angular/platform-browser';

// import { App } from './app/app';

// bootstrapApplication(App).catch((err) => console.error(err));


import {  platformBrowser } from '@angular/platform-browser'
import { AppModule } from './app/app.module'

platformBrowser()
  .bootstrapModule(AppModule)
  .catch((err) =>
    console.log(err.message)
  );
