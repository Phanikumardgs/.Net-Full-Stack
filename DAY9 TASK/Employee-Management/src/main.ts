
import Employee from "./models/Employee";
import Department from "./models/Department";

import {
    Manager,
    assignManager
} from "./models/Manager";

import { EmployeeService } from "./services/EmployeeService";

import type { EmployeeProfile } from "./models/Employee";

// Create Employee Service
const employeeService = new EmployeeService();

console.log("\n==================================");
console.log("   EMPLOYEE MANAGEMENT SYSTEM");
console.log("==================================");

// Create Department
const department = new Department(101, "IT");

console.log("\n----- DEPARTMENT DETAILS -----");
department.displayDepartment();

// Create Manager
const manager = new Manager(
    501,
    "Ramesh",
    "IT"
);

console.log("\n----- MANAGER DETAILS -----");
manager.displayManager();

// Employee Profile Objects
const profile1: EmployeeProfile = {
    age: 22,
    address: "Hyderabad"
};

const profile2: EmployeeProfile = {
    age: 23
};

// Create Employee 1
const employee1 = new Employee(
    1,
    "Phani Kumar",
    "phani@gmail.com",
    35000,
    ["TypeScript", "JavaScript", "HTML"],
    profile1
);

// Create Employee 2
const employee2 = new Employee(
    2,
    "Rahul",
    "rahul@gmail.com",
    40000,
    ["Python", "SQL", "React"],
    profile2
);

// Add Employees
console.log("\n----- ADDING EMPLOYEES -----");

employeeService.addEmployee(employee1);
employeeService.addEmployee(employee2);

// Assign Manager
console.log("\n----- MANAGER ASSIGNMENT -----");

assignManager(employee1);

// Display Employees
employeeService.displayEmployees();

// Update Salary
console.log("\n----- UPDATE SALARY -----");

employeeService.updateSalary(1, 45000);

// Display Updated Employees
employeeService.displayEmployees();

// Search Employee
console.log("\n----- SEARCH EMPLOYEE -----");

const result = employeeService.searchEmployee(2);

if (result) {
    console.log("Employee Found!");
    console.log(result.displayDetails());
} else {
    console.log("Employee Not Found!");
}

// Delete Employee
console.log("\n----- DELETE EMPLOYEE -----");

employeeService.deleteEmployee(2);

// Display Employees After Deletion
employeeService.displayEmployees();

// Property Validation
console.log("\n----- PROPERTY VALIDATION -----");

try {

    const invalidEmployee = new Employee(
        3,
        "",
        "test@gmail.com",
        25000,
        ["Java"],
        { age: 22 }
    );

} catch (error) {

    if (error instanceof Error) {
        console.log("Validation Error:", error.message);
    }
}

console.log("\n==================================");
console.log("   APPLICATION COMPLETED");
console.log("==================================");
