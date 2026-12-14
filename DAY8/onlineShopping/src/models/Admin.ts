import { User } from "./User";
import { Product } from "./Product";
import { ProductOperations } from "../interfaces/ProductOperations";

export class Admin extends User implements ProductOperations {
    private products: Product[] = [];

    constructor(userId: number, name: string, email: string) {
        super(userId, name, email, "Admin");
    }

    public displayRole(): void {
        console.log("Role: Administrator");
        this.showUserType();
    }

    public addProduct(product: Product): void {
        this.products.push(product);
        console.log(`Product "${product.getProductName()}" added successfully.`);
    }

    public updateProduct(productId: number, newPrice: number): void {
        const product = this.products.find(
            p => p.getProductId() === productId
        );

        if (product) {
            product.setPrice(newPrice);
            console.log(`Product ${productId} price updated successfully.`);
        } else {
            console.log("Product not found.");
        }
    }

    public deleteProduct(productId: number): void {
        const index = this.products.findIndex(
            p => p.getProductId() === productId
        );

        if (index !== -1) {
            this.products.splice(index, 1);
            console.log(`Product ${productId} deleted successfully.`);
        } else {
            console.log("Product not found.");
        }
    }

    public displayProducts(): void {
        console.log("\n--- Available Products ---");

        if (this.products.length === 0) {
            console.log("No products available.");
            return;
        }

        this.products.forEach(product => product.displayProduct());
    }

    public getProducts(): Product[] {
        return this.products;
    }
}
