// Runtime Polymorphism
// Method Overriding
class Customer {
    customerId;
    name;
    constructor(customerId, name) {
        this.customerId = customerId;
        this.name = name;
    }
    makePayment(payment) {
        payment.pay();
    }
}
class Payment {
    amount;
    constructor(amount) {
        this.amount = amount;
    }
    pay() {
        console.log(`Payment of ₹${this.amount}`);
    }
}
class UPI extends Payment {
    upiId;
    constructor(amount, upiId) {
        super(amount);
        this.upiId = upiId;
    }
    pay() {
        console.log(`₹${this.amount} paid using UPI: ${this.upiId}`);
    }
}
class CreditCard extends Payment {
    cardNumber;
    constructor(amount, cardNumber) {
        super(amount);
        this.cardNumber = cardNumber;
    }
    pay() {
        console.log(`₹${this.amount} paid using Credit Card: ${this.cardNumber}`);
    }
}
class NetBanking extends Payment {
    bankName;
    constructor(amount, bankName) {
        super(amount);
        this.bankName = bankName;
    }
    pay() {
        console.log(`₹${this.amount} paid using Net Banking: ${this.bankName}`);
    }
}
// Customer
const customer = new Customer(101, "Phani");
console.log(`Customer: ${customer.name}`);
// Different payment methods
const upiPayment = new UPI(1000, "phani@upi");
const cardPayment = new CreditCard(2000, 12345678);
const netBankingPayment = new NetBanking(3000, "SBI");
console.log("\n===== UPI PAYMENT =====");
customer.makePayment(upiPayment);
console.log("\n===== CREDIT CARD PAYMENT =====");
customer.makePayment(cardPayment);
console.log("\n===== NET BANKING PAYMENT =====");
customer.makePayment(netBankingPayment);
export {};
