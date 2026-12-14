"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.Product = void 0;
class Product {
    constructor(productId, productName, price) {
        this.productId = productId;
        this.productName = productName;
        if (price < 0) {
            console.log("Price cannot be negative. Price set to 0.");
            this.price = 0;
        }
        else {
            this.price = price;
        }
    }
    getProductId() {
        return this.productId;
    }
    getProductName() {
        return this.productName;
    }
    setProductName(productName) {
        this.productName = productName;
    }
    getPrice() {
        return this.price;
    }
    setPrice(price) {
        if (price < 0) {
            console.log("Price cannot be negative.");
            return;
        }
        this.price = price;
    }
    displayProduct() {
        console.log(`Product ID: ${this.productId}, ` +
            `Name: ${this.productName}, ` +
            `Price: ₹${this.price}`);
    }
}
exports.Product = Product;
