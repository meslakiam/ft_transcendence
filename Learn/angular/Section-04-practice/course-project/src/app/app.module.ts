import { NgModule } from "@angular/core";
import { AppComponent } from "./app.component";
import { Header } from "./header/header";
import { InvetmentResults } from "./invetment-results/invetment-results";
import { BrowserModule } from "@angular/platform-browser";
import { UserInputModule } from "./user-input/user-input.module";

@NgModule({
  declarations: [AppComponent, Header, InvetmentResults],
  imports: [BrowserModule, UserInputModule],
  bootstrap: [AppComponent]
})
export class AppModule {
}
