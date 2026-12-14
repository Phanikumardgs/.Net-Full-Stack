export class Product {
    private productId: number;
    private productName: string;
    private price: number;

    constructor(productId: number, productName: string, price: number) {
        this.productId = productId;
        this.productName = productName;

        if (price < 0) {
            console.log("Price cannot be negative. Price set to 0.");
            this.price = 0;
        } else {
            this.price = price;
        }
    }

    public getProductId(): number {
        return this.productId;
    }

    public getProductName(): string {
        return this.productName;
    }

    public setProductName(productName: string): void {
        this.productName = productName;
    }

    public getPrice(): number {
        return this.price;
    }

    public setPrice(price: number): void {
        if (price < 0) {
            console.log("Price cannot be negative.");
            return;
        }
        this.price = price;
    }

    public displayProduct(): void {
        console.log(
            `Product ID: ${this.productId}, ` +
            `Name: ${this.productName}, ` +
            `Price: ₹${this.price}`
        );
    }
}
