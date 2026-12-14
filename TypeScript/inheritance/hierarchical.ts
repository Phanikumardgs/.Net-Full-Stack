// Hierarchical Inheritance

class BankAccount {
    accountNumber: number;
    balance: number;

    constructor(accountNumber: number, balance: number) {
        this.accountNumber = accountNumber;
        this.balance = balance;
    }

    deposit(amount: number): void {
        this.balance += amount;
        console.log(`Deposited: ₹${amount}`);
        console.log(`Balance: ₹${this.balance}`);
    }

    withdraw(amount: number): void {
        if (amount <= this.balance) {
            this.balance -= amount;
            console.log(`Withdrawn: ₹${amount}`);
            console.log(`Balance: ₹${this.balance}`);
        } else {
            console.log("Insufficient balance.");
        }
    }
}

class SavingsAccount extends BankAccount {
    interestRate: number;

    constructor(
        accountNumber: number,
        balance: number,
        interestRate: number
    ) {
        super(accountNumber, balance);
        this.interestRate = interestRate;
    }

    calculateInterest(): void {
        const interest = this.balance * this.interestRate / 100;

        console.log(`Interest: ₹${interest}`);
    }
}

class CurrentAccount extends BankAccount {
    overdraftLimit: number;

    constructor(
        accountNumber: number,
        balance: number,
        overdraftLimit: number
    ) {
        super(accountNumber, balance);
        this.overdraftLimit = overdraftLimit;
    }

    checkOverdraft(): void {
        console.log(`Overdraft Limit: ₹${this.overdraftLimit}`);
    }
}


// Savings Account
const savings = new SavingsAccount(
    1001,
    50000,
    7
);

console.log("===== SAVINGS ACCOUNT =====");

console.log(`Account Number: ${savings.accountNumber}`);
savings.deposit(5000);
savings.calculateInterest();


// Current Account
const current = new CurrentAccount(
    2001,
    30000,
    10000
);

console.log("\n===== CURRENT ACCOUNT =====");

console.log(`Account Number: ${current.accountNumber}`);
current.withdraw(5000);
current.checkOverdraft();