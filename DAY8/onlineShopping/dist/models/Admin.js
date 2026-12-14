"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.Admin = void 0;
const User_1 = require("./User");
class Admin extends User_1.User {
    constructor(userId, name, email) {
        super(userId, name, email, "Admin");
        this.products = [];
    }
    displayRole() {
        console.log("Role: Administrator");
        this.showUserType();
    }
    addProduct(product) {
        this.products.push(product);
        console.log(`Product "${product.getProductName()}" added successfully.`);
    }
    updateProduct(productId, newPrice) {
        const product = this.products.find(p => p.getProductId() === productId);
        if (product) {
            product.setPrice(newPrice);
            console.log(`Product ${productId} price updated successfully.`);
        }
        else {
            console.log("Product not found.");
        }
    }
    deleteProduct(productId) {
        const index = this.products.findIndex(p => p.getProductId() === productId);
        if (index !== -1) {
            this.products.splice(index, 1);
            console.log(`Product ${productId} deleted successfully.`);
        }
        else {
            console.log("Product not found.");
        }
    }
    displayProducts() {
        console.log("\n--- Available Products ---");
        if (this.products.length === 0) {
            console.log("No products available.");
            return;
        }
        this.products.forEach(product => product.displayProduct());
    }
    getProducts() {
        return this.products;
    }
}
exports.Admin = Admin;
