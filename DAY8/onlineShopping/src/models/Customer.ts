import { User } from "./User";
import { ShoppingUtils } from "../utils/ShoppingUtils";

export interface Order {
    orderId: string;
    customerName: string;
    productName: string;
    quantity: number;
    total: number;
}

export class Customer extends User {
    private orders: Order[] = [];

    constructor(userId: number, name: string, email: string) {
        super(userId, name, email, "Customer");
    }

    public displayRole(): void {
        console.log("Role: Customer");
        this.showUserType();
    }

    public placeOrder(productName: string): void;
    public placeOrder(productName: string, quantity: number): void;
    public placeOrder(productName: string, quantity: number, couponCode: string): void;

    public placeOrder(
        productName: string,
        quantity: number = 1,
        couponCode?: string
    ): void {
        const price = 1000;
        let total = ShoppingUtils.calculateTotal(price, quantity);

        if (couponCode) {
            total = ShoppingUtils.calculateDiscount(total, 10);
        }

        const orderId = ShoppingUtils.generateOrderId();

        const order: Order = {
            orderId,
            customerName: this.name,
            productName,
            quantity,
            total
        };

        this.orders.push(order);

        console.log("\n--- Order Details ---");
        console.log(`Order ID: ${orderId}`);
        console.log(`Customer: ${this.name}`);
        console.log(`Product: ${productName}`);
        console.log(`Quantity: ${quantity}`);

        if (couponCode) {
            console.log(`Coupon: ${couponCode}`);
        }

        console.log(`Total: ₹${total}`);
    }

    public getOrders(): Order[] {
        return this.orders;
    }
}
