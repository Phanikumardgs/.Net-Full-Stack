"use strict";
// Hierarchical Inheritance
class BankAccount {
    accountNumber;
    balance;
    constructor(accountNumber, balance) {
        this.accountNumber = accountNumber;
        this.balance = balance;
    }
    deposit(amount) {
        this.balance += amount;
        console.log(`Deposited: ₹${amount}`);
        console.log(`Balance: ₹${this.balance}`);
    }
    withdraw(amount) {
        if (amount <= this.balance) {
            this.balance -= amount;
            console.log(`Withdrawn: ₹${amount}`);
            console.log(`Balance: ₹${this.balance}`);
        }
        else {
            console.log("Insufficient balance.");
        }
    }
}
class SavingsAccount extends BankAccount {
    interestRate;
    constructor(accountNumber, balance, interestRate) {
        super(accountNumber, balance);
        this.interestRate = interestRate;
    }
    calculateInterest() {
        const interest = this.balance * this.interestRate / 100;
        console.log(`Interest: ₹${interest}`);
    }
}
class CurrentAccount extends BankAccount {
    overdraftLimit;
    constructor(accountNumber, balance, overdraftLimit) {
        super(accountNumber, balance);
        this.overdraftLimit = overdraftLimit;
    }
    checkOverdraft() {
        console.log(`Overdraft Limit: ₹${this.overdraftLimit}`);
    }
}
// Savings Account
const savings = new SavingsAccount(1001, 50000, 7);
console.log("===== SAVINGS ACCOUNT =====");
console.log(`Account Number: ${savings.accountNumber}`);
savings.deposit(5000);
savings.calculateInterest();
// Current Account
const current = new CurrentAccount(2001, 30000, 10000);
console.log("\n===== CURRENT ACCOUNT =====");
console.log(`Account Number: ${current.accountNumber}`);
current.withdraw(5000);
current.checkOverdraft();
