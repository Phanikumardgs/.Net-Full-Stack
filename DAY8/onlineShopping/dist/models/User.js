"use strict";
Object.defineProperty(exports, "__esModule", { value: true });
exports.User = void 0;
class User {
    constructor(userId, name, email, userType) {
        this.userId = userId;
        this.name = name;
        this.email = email;
        this.userType = userType;
    }
    login() {
        console.log(`${this.name} logged in successfully.`);
    }
    showUserType() {
        console.log(`User Type: ${this.userType}`);
    }
}
exports.User = User;
