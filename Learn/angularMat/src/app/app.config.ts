// ApplicationConfig = type of the app config, provideBrowserGlobalErrorListeners = catches uncaught browser errors
import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
// enables the Angular router
import { provideRouter } from '@angular/router';
// the list of routes defined in app.routes.ts
import { routes } from './app.routes';

// global config passed to bootstrapApplication() in main.ts
export const appConfig: ApplicationConfig = {
  // app-wide providers, available to every component and service
  providers: [
    // sends window errors / unhandled promise rejections to Angular's ErrorHandler
    provideBrowserGlobalErrorListeners(),
    // registers the router with our routes
    provideRouter(routes)
  ]
};
