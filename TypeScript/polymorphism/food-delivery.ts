// Method Overriding
// Food Delivery Application

class Customer {
    customerId: number;
    name: string;

    constructor(customerId: number, name: string) {
        this.customerId = customerId;
        this.name = name;
    }

    placeOrder(restaurant: Restaurant): void {
        restaurant.prepareFood();
    }
}

class Restaurant {
    restaurantName: string;

    constructor(restaurantName: string) {
        this.restaurantName = restaurantName;
    }

    prepareFood(): void {
        console.log(`${this.restaurantName} is preparing food.`);
    }
}

class PizzaRestaurant extends Restaurant {
    pizzaType: string;

    constructor(
        restaurantName: string,
        pizzaType: string
    ) {
        super(restaurantName);
        this.pizzaType = pizzaType;
    }

    override prepareFood(): void {
        console.log(
            `${this.restaurantName} is preparing ${this.pizzaType} pizza.`
        );
    }
}

class BiryaniRestaurant extends Restaurant {
    biryaniType: string;

    constructor(
        restaurantName: string,
        biryaniType: string
    ) {
        super(restaurantName);
        this.biryaniType = biryaniType;
    }

    override prepareFood(): void {
        console.log(
            `${this.restaurantName} is preparing ${this.biryaniType} biryani.`
        );
    }
}

class BurgerRestaurant extends Restaurant {
    burgerType: string;

    constructor(
        restaurantName: string,
        burgerType: string
    ) {
        super(restaurantName);
        this.burgerType = burgerType;
    }

    override prepareFood(): void {
        console.log(
            `${this.restaurantName} is preparing ${this.burgerType} burger.`
        );
    }
}


// Customer
const customer = new Customer(
    101,
    "Phani"
);

console.log(`Customer: ${customer.name}`);


// Restaurants
const pizzaRestaurant = new PizzaRestaurant(
    "Pizza House",
    "Cheese"
);

const biryaniRestaurant = new BiryaniRestaurant(
    "Biryani Palace",
    "Chicken"
);

const burgerRestaurant = new BurgerRestaurant(
    "Burger Point",
    "Veg"
);


// Runtime Polymorphism

console.log("\n===== PIZZA ORDER =====");
customer.placeOrder(pizzaRestaurant);

console.log("\n===== BIRYANI ORDER =====");
customer.placeOrder(biryaniRestaurant);

console.log("\n===== BURGER ORDER =====");
customer.placeOrder(burgerRestaurant);
export {};