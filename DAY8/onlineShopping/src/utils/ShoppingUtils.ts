export namespace ShoppingUtils {
    export function calculateDiscount(
        amount: number,
        discountPercentage: number
    ): number {
        const discount = amount * discountPercentage / 100;
        return amount - discount;
    }

    export function calculateTotal(
        price: number,
        quantity: number
    ): number {
        return price * quantity;
    }

    export function generateOrderId(): string {
        return "ORD-" + Math.floor(Math.random() * 100000);
    }
}
