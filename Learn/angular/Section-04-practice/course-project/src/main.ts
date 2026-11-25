// import { bootstrapApplication } from '@angular/platform-browser';

import { platformBrowser } from "@angular/platform-browser";
import { AppModule } from "./app/app.module";

// import { AppComponent } from './app/app.component';

// bootstrapApplication(AppComponent).catch((err) => console.error(err));

platformBrowser().bootstrapModule(AppModule)
