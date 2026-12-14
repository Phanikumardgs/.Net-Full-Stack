"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.Customer = void 0;
const User_1 = require("./User");
const ShoppingUtils_1 = require("../utils/ShoppingUtils");
class Customer extends User_1.User {
    constructor(userId, name, email) {
        super(userId, name, email, "Customer");
        this.orders = [];
    }
    displayRole() {
        console.log("Role: Customer");
        this.showUserType();
    }
    placeOrder(productName, quantity = 1, couponCode) {
        const price = 1000;
        let total = ShoppingUtils_1.ShoppingUtils.calculateTotal(price, quantity);
        if (couponCode) {
            total = ShoppingUtils_1.ShoppingUtils.calculateDiscount(total, 10);
        }
        const orderId = ShoppingUtils_1.ShoppingUtils.generateOrderId();
        const order = {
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
    getOrders() {
        return this.orders;
    }
}
exports.Customer = Customer;
