"use strict";
var __decorate = (this && this.__decorate) || function (decorators, target, key, desc) {
    var c = arguments.length, r = c < 3 ? target : desc === null ? desc = Object.getOwnPropertyDescriptor(target, key) : desc, d;
    if (typeof Reflect === "object" && typeof Reflect.decorate === "function") r = Reflect.decorate(decorators, target, key, desc);
    else for (var i = decorators.length - 1; i >= 0; i--) if (d = decorators[i]) r = (c < 3 ? d(r) : c > 3 ? d(target, key, r) : d(target, key)) || r;
    return c > 3 && r && Object.defineProperty(target, key, r), r;
};
Object.defineProperty(exports, "__esModule", { value: true });
exports.EmployeeService = void 0;
const LogMethod_1 = require("../decorators/LogMethod");
class EmployeeService {
    constructor() {
        this.employees = [];
    }
    // Add Employee
    addEmployee(employee) {
        const existing = this.employees.find(emp => emp.id === employee.id);
        if (existing) {
            console.log("Employee ID already exists!");
            return;
        }
        this.employees.push(employee);
        console.log("Employee Added Successfully!");
    }
    // Display Employees
    displayEmployees() {
        console.log("\n===== EMPLOYEE LIST =====");
        if (this.employees.length === 0) {
            console.log("No employees found!");
            return;
        }
        this.employees.forEach(employee => {
            console.log(employee.displayDetails());
        });
    }
    // Update Salary
    updateSalary(employeeId, newSalary) {
        const employee = this.employees.find(emp => emp.id === employeeId);
        if (employee) {
            employee.salary = newSalary;
            console.log(`Salary updated successfully for ${employee.name}`);
        }
        else {
            console.log("Employee not found!");
        }
    }
    // Search Employee
    searchEmployee(employeeId) {
        return this.employees.find(emp => emp.id === employeeId);
    }
    // Delete Employee
    deleteEmployee(employeeId) {
        const index = this.employees.findIndex(emp => emp.id === employeeId);
        if (index !== -1) {
            this.employees.splice(index, 1);
            console.log("Employee deleted successfully!");
        }
        else {
            console.log("Employee not found!");
        }
    }
}
exports.EmployeeService = EmployeeService;
__decorate([
    LogMethod_1.LogMethod
], EmployeeService.prototype, "addEmployee", null);
__decorate([
    LogMethod_1.LogMethod
], EmployeeService.prototype, "updateSalary", null);
