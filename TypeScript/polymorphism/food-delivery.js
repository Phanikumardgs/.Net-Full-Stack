// Method Overriding
// Food Delivery Application
class Customer {
    customerId;
    name;
    constructor(customerId, name) {
        this.customerId = customerId;
        this.name = name;
    }
    placeOrder(restaurant) {
        restaurant.prepareFood();
    }
}
class Restaurant {
    restaurantName;
    constructor(restaurantName) {
        this.restaurantName = restaurantName;
    }
    prepareFood() {
        console.log(`${this.restaurantName} is preparing food.`);
    }
}
class PizzaRestaurant extends Restaurant {
    pizzaType;
    constructor(restaurantName, pizzaType) {
        super(restaurantName);
        this.pizzaType = pizzaType;
    }
    prepareFood() {
        console.log(`${this.restaurantName} is preparing ${this.pizzaType} pizza.`);
    }
}
class BiryaniRestaurant extends Restaurant {
    biryaniType;
    constructor(restaurantName, biryaniType) {
        super(restaurantName);
        this.biryaniType = biryaniType;
    }
    prepareFood() {
        console.log(`${this.restaurantName} is preparing ${this.biryaniType} biryani.`);
    }
}
class BurgerRestaurant extends Restaurant {
    burgerType;
    constructor(restaurantName, burgerType) {
        super(restaurantName);
        this.burgerType = burgerType;
    }
    prepareFood() {
        console.log(`${this.restaurantName} is preparing ${this.burgerType} burger.`);
    }
}
// Customer
const customer = new Customer(101, "Phani");
console.log(`Customer: ${customer.name}`);
// Restaurants
const pizzaRestaurant = new PizzaRestaurant("Pizza House", "Cheese");
const biryaniRestaurant = new BiryaniRestaurant("Biryani Palace", "Chicken");
const burgerRestaurant = new BurgerRestaurant("Burger Point", "Veg");
// Runtime Polymorphism
console.log("\n===== PIZZA ORDER =====");
customer.placeOrder(pizzaRestaurant);
console.log("\n===== BIRYANI ORDER =====");
customer.placeOrder(biryaniRestaurant);
console.log("\n===== BURGER ORDER =====");
customer.placeOrder(burgerRestaurant);
export {};
