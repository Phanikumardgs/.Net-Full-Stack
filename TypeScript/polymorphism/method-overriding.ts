// Runtime Polymorphism
// Method Overriding

class Customer {
    customerId: number;
    name: string;

    constructor(customerId: number, name: string) {
        this.customerId = customerId;
        this.name = name;
    }

    makePayment(payment: Payment): void {
        payment.pay();
    }
}

class Payment {
    amount: number;

    constructor(amount: number) {
        this.amount = amount;
    }

    pay(): void {
        console.log(`Payment of ₹${this.amount}`);
    }
}

class UPI extends Payment {
    upiId: string;

    constructor(amount: number, upiId: string) {
        super(amount);
        this.upiId = upiId;
    }

    override pay(): void {
        console.log(
            `₹${this.amount} paid using UPI: ${this.upiId}`
        );
    }
}

class CreditCard extends Payment {
    cardNumber: number;

    constructor(amount: number, cardNumber: number) {
        super(amount);
        this.cardNumber = cardNumber;
    }

    override pay(): void {
        console.log(
            `₹${this.amount} paid using Credit Card: ${this.cardNumber}`
        );
    }
}

class NetBanking extends Payment {
    bankName: string;

    constructor(amount: number, bankName: string) {
        super(amount);
        this.bankName = bankName;
    }

    override pay(): void {
        console.log(
            `₹${this.amount} paid using Net Banking: ${this.bankName}`
        );
    }
}


// Customer
const customer = new Customer(101, "Phani");

console.log(`Customer: ${customer.name}`);


// Different payment methods
const upiPayment = new UPI(
    1000,
    "phani@upi"
);

const cardPayment = new CreditCard(
    2000,
    12345678
);

const netBankingPayment = new NetBanking(
    3000,
    "SBI"
);


console.log("\n===== UPI PAYMENT =====");
customer.makePayment(upiPayment);

console.log("\n===== CREDIT CARD PAYMENT =====");
customer.makePayment(cardPayment);

console.log("\n===== NET BANKING PAYMENT =====");
customer.makePayment(netBankingPayment);
export {};