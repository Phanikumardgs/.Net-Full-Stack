import { Admin } from "./models/Admin";
import { Customer, Order } from "./models/Customer";
import { Product } from "./models/Product";
import { Storage } from "./generics/Storage";
import { ShoppingUtils } from "./utils/ShoppingUtils";

const admin = new Admin(1, "Phani Admin", "admin@gmail.com");
const customer = new Customer(2, "Phani Kumar", "phani@gmail.com");

admin.login();
customer.login();

console.log("\n--- User Roles ---");
admin.displayRole();
customer.displayRole();

const laptop = new Product(101, "Laptop", 50000);
const phone = new Product(102, "Smartphone", 30000);
const headphones = new Product(103, "Headphones", 2000);

console.log("\n--- Adding Products ---");
admin.addProduct(laptop);
admin.addProduct(phone);
admin.addProduct(headphones);

admin.displayProducts();

console.log("\n--- Updating Product ---");
admin.updateProduct(103, 2500);
admin.displayProducts();

console.log("\n--- Deleting Product ---");
admin.deleteProduct(102);
admin.displayProducts();

console.log("\n--- Customer Orders ---");
customer.placeOrder("Laptop");
customer.placeOrder("Headphones", 2);
customer.placeOrder("Laptop", 1, "SAVE10");

console.log("\n--- Generic Storage ---");

const productStorage = new Storage<Product>();
productStorage.addItem(laptop);
productStorage.addItem(phone);
productStorage.addItem(headphones);
console.log("Products stored:", productStorage.getAllItems().length);

const customerStorage = new Storage<Customer>();
customerStorage.addItem(customer);
console.log("Customers stored:", customerStorage.getAllItems().length);

const orderStorage = new Storage<Order>();
customer.getOrders().forEach(order => orderStorage.addItem(order));
console.log("Orders stored:", orderStorage.getAllItems().length);

console.log("\n--- Shopping Utilities ---");

const total = ShoppingUtils.calculateTotal(5000, 2);
console.log(`Total Amount: ₹${total}`);

const discountedTotal = ShoppingUtils.calculateDiscount(total, 10);
console.log(`After 10% Discount: ₹${discountedTotal}`);

const orderId = ShoppingUtils.generateOrderId();
console.log(`Generated Order ID: ${orderId}`);
