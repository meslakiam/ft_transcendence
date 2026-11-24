import { Component, inject, input, output, signal } from "@angular/core";
import { HttpClient } from "@angular/common/http";
import { environment } from "../../../../../environments/environment";
import { CartService } from "../../../../core/services/cart.service";
import { Icon } from "../../../../shared/components/icon/icon";
import { Button } from "../../../../shared/components/button/button";
import { Separator } from "../../../../shared/directives/separator";
import { CurrencyPipe } from "@angular/common";
import { Alert } from "../../../../shared/components/alert/alert";
import { TranslocoPipe } from "@jsverse/transloco";

export type DeliveryMethod = {
  id: number;
  name: string;
  carrier: string;
  time: string;
  price: number;
};

@Component({
  imports: [Icon, Button, Separator, CurrencyPipe, Alert, TranslocoPipe],
  selector: "app-delivery-step",
  styleUrls: ["../style.css", "./delivery-step.css"],
  templateUrl: "./delivery-step.html",
})
export class DeliveryStep {
  next = output<number>();
  back = output<number>();
  deliveryMethod = output<DeliveryMethod>();
  selectedId = input<number | null>(null);
  alert = signal<boolean>(false);

  private http = inject(HttpClient);
  private cart = inject(CartService);
  deliveryMethods = signal<DeliveryMethod[]>([]);
  saving = signal(false);
  saveFailed = signal(false);

  constructor() {
    this.http.get<Array<{
      id: number;
      shortName: string;
      description: string;
      deliveryTime: string;
      price: number;
    }>>(environment.ApiUrl + "delivery-methods").subscribe({
      next: (methods) => {
        const choices = methods.map(m => ({
          id: m.id,
          name: m.description,
          carrier: m.shortName,
          time: m.deliveryTime,
          price: m.price,
        }));
        this.deliveryMethods.set(choices);
        const saved = choices.find(m => m.id === this.cart.cart()?.deliveryMethodId);
        if (saved && this.selectedId() === null) this.deliveryMethod.emit(saved);
      },
      error: () => this.saveFailed.set(true),
    });
  }

  onSubmit() {
    if (this.saving()) return;
    const id = this.selectedId();
    if (id === null) {
      this.alert.set(true);
      return;
    }

    this.saving.set(true);
    this.saveFailed.set(false);
    this.cart.setDeliveryMethod(id).subscribe({
      next: () => {
        this.saving.set(false);
        this.next.emit(3);
      },
      error: () => {
        this.saving.set(false);
        this.saveFailed.set(true);
      },
    });
  }
}
