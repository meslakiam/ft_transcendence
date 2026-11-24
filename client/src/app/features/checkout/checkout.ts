import { Component, computed, effect, inject, signal } from "@angular/core";
import { HttpClient, HttpErrorResponse } from "@angular/common/http";
import { environment } from "../../../environments/environment";
import { Address } from "../../shared/models/user";
import { AddressStep } from "./steps/address-step/address-step";
import {
  DeliveryMethod,
  DeliveryStep,
} from "./steps/delivery-step/delivery-step";
import { PaymentStep } from "./steps/payment-step/payment-step";
import { ReviewStep } from "./steps/review-step/review-step";
import { Icon } from "../../shared/components/icon/icon";
import { TranslocoPipe } from "@jsverse/transloco";
import { CurrencyPipe } from "@angular/common";
import { CartService } from "../../core/services/cart.service";
import { AccountService } from "../../core/services/account.service";

@Component({
  imports: [
    AddressStep,
    PaymentStep,
    ReviewStep,
    TranslocoPipe,
    CurrencyPipe,
    Icon,
    DeliveryStep,
  ],
  selector: "app-checkout",
  styleUrl: "./checkout.css",
  templateUrl: "./checkout.html",
})
export class Checkout {
  checkoutSteps = signal<number>(1);
  cartServ = inject(CartService);
  accountServ = inject(AccountService);
  private http = inject(HttpClient);
  shippingAddress = signal<Address | null>(null);
  submitting = signal(false);
  submitError = signal<string | null>(null);
  createdOrderId = signal<number | null>(null);
  confirmedTotal = signal<number | null>(null);
  private checkoutId = sessionStorage.getItem("checkoutId") ?? crypto.randomUUID();
  clientDeliveryMethod = signal<DeliveryMethod | null>(null);
  steps = ["address", "delivery", "payment", "review"];

  constructor() {
    sessionStorage.setItem("checkoutId", this.checkoutId);
    effect(() => {
      this.checkoutSteps(); // run again every time the step changes
      window.scrollTo({ top: 0, behavior: "smooth" });
    });
  }

  count = this.cartServ.count;
  subtotal = computed(() =>
    (this.cartServ.cart()?.items ?? []).reduce(
      (sum, item) => sum + item.price * item.quantity,
      0,
    ),
  );

  total = computed(
    () => this.subtotal() + (this.clientDeliveryMethod()?.price ?? 0),
  );
  submitOrder() {
    if (this.submitting() || this.createdOrderId() !== null) return;
    const shippingAddress =
      this.shippingAddress() ?? this.accountServ.currentUser()?.address;
    if (!shippingAddress || !this.clientDeliveryMethod()) {
      this.submitError.set("Complete your delivery address and method first.");
      return;
    }

    this.submitError.set(null);
    this.submitting.set(true);
    this.http.post<{ id: number; total: number }>(
      environment.ApiUrl + "orders",
      { checkoutId: this.checkoutId, shippingAddress },
    ).subscribe({
      next: (order) => {
        this.confirmedTotal.set(order.total);
        this.createdOrderId.set(order.id);
        this.cartServ.clearCheckoutCart();
        sessionStorage.removeItem("checkoutId");
        this.checkoutId = crypto.randomUUID();
        this.submitting.set(false);
      },
      error: (error: HttpErrorResponse) => {
        const body = error.error;
        const message = typeof body === "string"
          ? body
          : (body?.detail ?? body?.message ?? "Could not create the order.");
        this.submitError.set(message);
        this.submitting.set(false);
      },
    });
  }
}
