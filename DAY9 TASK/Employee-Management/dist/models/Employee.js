"use strict";
var __decorate = (this && this.__decorate) || function (decorators, target, key, desc) {
    var c = arguments.length, r = c < 3 ? target : desc === null ? desc = Object.getOwnPropertyDescriptor(target, key) : desc, d;
    if (typeof Reflect === "object" && typeof Reflect.decorate === "function") r = Reflect.decorate(decorators, target, key, desc);
    else for (var i = decorators.length - 1; i >= 0; i--) if (d = decorators[i]) r = (c < 3 ? d(r) : c > 3 ? d(target, key, r) : d(target, key)) || r;
    return c > 3 && r && Object.defineProperty(target, key, r), r;
};
Object.defineProperty(exports, "__esModule", { value: true });
const LogClass_1 = require("../decorators/LogClass");
const Required_1 = require("../decorators/Required");
// Class Decorator
let Employee = class Employee {
    constructor(id, name, email, salary, skills, profile) {
        this.id = id;
        this.name = name;
        this.email = email;
        this.salary = salary;
        this.skills = skills;
        this.profile = profile;
        this.isActive = true;
        this.status = "Active";
    }
    // Function with return type
    displayDetails() {
        return `
        Employee ID: ${this.id}
        Employee Name: ${this.name}
        Email: ${this.email}
        Salary: ${this.salary}
        Skills: ${this.skills.join(", ")}
        Active: ${this.isActive}
        Status: ${this.status}
        Age: ${this.profile.age}
        Address: ${this.profile.address ?? "Not provided"}
        `;
    }
};
__decorate([
    Required_1.Required
], Employee.prototype, "id", void 0);
__decorate([
    Required_1.Required
], Employee.prototype, "name", void 0);
__decorate([
    Required_1.Required
], Employee.prototype, "email", void 0);
Employee = __decorate([
    LogClass_1.LogClass
], Employee);
exports.default = Employee;
